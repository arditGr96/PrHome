using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using PrHome.Data;
using PrHome.Models;
using PrHome.ViewModels;

namespace PrHome.Controllers
{
    [Authorize]
    public class ChipController : Controller
    {
        private readonly PrHomeDbContext _con;
        public ChipController(PrHomeDbContext con) : base()
        {
            _con = con;
        }

        [HttpGet]
        public IActionResult GetChip(string productId)  // Changed to string to handle potential invalid inputs
        {
            try
            {
                // Parse productId safely
                if (!int.TryParse(productId, out int id))
                {
                    // Return empty view if invalid ID
                    return PartialView("PartialView/_GetChip", new List<ChipVM> ());
                }

                var chips = _con.Chip
                    .Where(c => c.ProductId == id)
                    .Select(c => new ChipVM()
                    {
                        Id = c.Id,
                        NumriSerik = c.NumriSerik ?? "",
                        Pershkrimi = c.Pershkrimi ?? "",
                        Banesa = c.Product != null ?
                            $"{c.Product.Bloku} - {c.Product.NrBaneses}/{c.Product.Kati}/{c.Product.Siperfaqja}" : "",
                        IsPaid = c.IsPaid,
                        IsActive = c.IsActive
                    })
                    .ToList() ?? new List<ChipVM> ();

                return PartialView("PartialView/_GetChip", chips);
            }
            catch (Exception ex)
            {
                // Return empty view in case of error
                return PartialView("PartialView/_GetChip", new List<ChipVM> ());
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreatePost([FromBody] ChipCreateModelVM model)
        {
            try
            {
                var chip = new Chip
                {
                    NumriSerik = model.NumriSerik ?? "",
                    Pershkrimi = model.Pershkrimi ?? "",
                    ProductId = model.ProductId,
                    IsActive = true,
                    IsPaid = false
                };

                _con.Chip.Add(chip);
                await _con.SaveChangesAsync();

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                // Log the exception
                return Json(new { success = false, message = "Failed to save chip" });
            }
        }


        [HttpPost("/Chip/Delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var chip = await _con.Chip.FindAsync(id);

                if (chip == null)
                {
                    return NotFound();
                }

                _con.Chip.Remove(chip);
                await _con.SaveChangesAsync();

                return Ok();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting chip: {ex.Message}");
                return StatusCode(500, "Internal server error");
            }
        }



    }
}
