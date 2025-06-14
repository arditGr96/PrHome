using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PrHome.Data;
using PrHome.Models;
using System.Linq.Expressions;

namespace PrHome.Controllers
{
    public class ExpensesCategoryController : Controller
    {

        private readonly PrHomeDbContext _con;
        public ExpensesCategoryController(PrHomeDbContext con) : base()
        {
            _con = con;
        }

        public async Task<IActionResult> GetExpensesCategory()
        {
            var expensesCategory = await _con.ExpensesCategory.ToListAsync();
          return View(expensesCategory);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new ExpensesCategory());
        }

        [HttpPost]
        public async Task<IActionResult> Create(ExpensesCategory category)
        {
            if (!ModelState.IsValid)
            {
                return View(category);
            }

            _con.ExpensesCategory.Add(category);
            await _con.SaveChangesAsync();

            return RedirectToAction("GetExpensesCategory");
        }


        [HttpPost]
        public async Task<IActionResult> Edit(int id, string name)
        {
            var category = await _con.ExpensesCategory.FirstOrDefaultAsync(x => x.Id == id);
            if (category == null) return NotFound();

            category.Name = name;
            _con.ExpensesCategory.Update(category);
            await _con.SaveChangesAsync();

            return Ok(category);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var category = await _con.ExpensesCategory.FindAsync(id);
            if (category == null) return NotFound();

            _con.ExpensesCategory.Remove(category);
            await _con.SaveChangesAsync();

            return Ok();
        }


    }
}
