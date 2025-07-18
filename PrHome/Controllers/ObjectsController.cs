using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PrHome.Data;
using PrHome.Models;
using Object = PrHome.Models.Object;

namespace PrHome.Controllers
{
    public class ObjectsController : Controller
    {

        private readonly PrHomeDbContext _con;
        public ObjectsController(PrHomeDbContext con)
        {
            _con = con;
        }

        public async Task<IActionResult>GetObjects()
        {
            var item =await _con.Object.ToListAsync();

            return View(item);
        }

        //public async Task<IActionResult> GetObjectsById(int id )
        //{
        //    var item = await _con.Objects.Where(x=>x.Id==id).FirstOrDefaultAsync();

        //    return View(item);
        //}


        [HttpGet]
        public IActionResult Create()
        {
            return View(new Object());
        }

        [HttpPost]
        public async Task<IActionResult> Create(Object item)
        {
            if (!ModelState.IsValid)
            {
                return View(item);
            }

            _con.Object.Add(item);
            await _con.SaveChangesAsync();

            return RedirectToAction("Create");
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, string name)
        {
            var item = await _con.Object.FirstOrDefaultAsync(x => x.Id == id);
            if (item == null) return NotFound();

            item.Name = name;
            _con.Object.Update(item);
            await _con.SaveChangesAsync();

            return Ok(item);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _con.Object.FindAsync(id);
            if (item == null) return NotFound();
                
            _con.Object.Remove(item);
            await _con.SaveChangesAsync();

            return Ok();
        }

    }
}
