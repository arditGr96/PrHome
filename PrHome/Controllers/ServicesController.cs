using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PrHome.Data;
using PrHome.Models;

namespace PrHome.Controllers
{
    [Authorize]
    public class ServicesController : Controller
    {
        private readonly PrHomeDbContext _con;
        public ServicesController(PrHomeDbContext con) : base()
        {
            _con = con;
        }

        public async Task<IActionResult> GetServices(int objectId)
        {

            TempData["CurrentObjectId"] = objectId;

            var status = await _con.Services.ToListAsync();
            return View(status);
        }

        public async Task<IActionResult> Create()
        {
            var ent = new Services();
            return await Task.FromResult(View(ent));
        }


        [HttpPost]
        public async Task<IActionResult> Create(Services status)
        {
            if (ModelState.IsValid)
            {
                _con.Add(status);
                await _con.SaveChangesAsync();
                return RedirectToAction("GetServices", "Services");
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, string name)
        {
            // Retrieve the client by its ID
            var ent = await _con.Services.FirstOrDefaultAsync(x => x.Id == id);

            // Check if the client exists
            if (ent == null)
            {
                return NotFound();
            }

            ent.Name = name;

            _con.Services.Update(ent);
            await _con.SaveChangesAsync();

            return Ok(ent);
        }


        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var ent = await _con.Services.FindAsync(id);

            if (ent == null)
            {
                return NotFound();
            }

            _con.Services.Remove(ent);
            await _con.SaveChangesAsync();

            return Ok();
        }


    }
}
