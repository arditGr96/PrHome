using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PrHome.Data;
using PrHome.Models;

namespace PrHome.Controllers
{
    [Authorize]
    public class StatusController : Controller
    {
        private readonly PrHomeDbContext _con;
        public StatusController(PrHomeDbContext con) : base()
        {
            _con = con;
        }

        public async Task<IActionResult> GetStatus(int objectId)
        {

            TempData["CurrentObjectId"] = objectId;

            var status = await _con.Status.ToListAsync();
            return View(status);
        }

        public async Task<IActionResult> Create()
        {
            var ent = new Status();
            return await Task.FromResult(View(ent));
        }


        [HttpPost]
        public async Task<IActionResult> Create(Status status)
        {
            if (ModelState.IsValid)
            {
                _con.Add(status);
                await _con.SaveChangesAsync();
                return RedirectToAction("GetStatus", "Status");
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, string name)
        {
            // Retrieve the client by its ID
            var status = await _con.Status.FirstOrDefaultAsync(x => x.Id == id);

            // Check if the client exists
            if (status == null)
            {
                return NotFound();
            }

            status.Name = name;

            _con.Status.Update(status);
            await _con.SaveChangesAsync();

            return Ok(status);
        }


        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var status = await _con.Status.FindAsync(id);

            if (status == null)
            {
                return NotFound();
            }

            _con.Status.Remove(status);
            await _con.SaveChangesAsync();

            return Ok();
        }


    }
}
