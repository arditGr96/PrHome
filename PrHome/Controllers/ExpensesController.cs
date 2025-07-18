using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PrHome.Data;
using PrHome.Models;
using PrHome.ViewModels;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace PrHome.Controllers
{
    public class ExpensesController : Controller
    {
        private readonly PrHomeDbContext _con;
        public ExpensesController(PrHomeDbContext con) : base()
        {
            _con = con;
        }


        public async Task<IActionResult> GetExpenses(
            DateTime? startDate,
            DateTime? endDate,
            int? categoryId,
            int objectId)
        {

            TempData["CurrentObjectId"] = objectId;

            var expenses = await _con.Expenses
                .Include(x => x.ExpensesCategory)
                .ToListAsync();
            return View(expenses);
        }

        [HttpGet]
        public IActionResult Create(int objectId)
        {

            TempData["CurrentObjectId"] = objectId;

            var viewModel = new ExpensesCreateViewModel
            {
                ExpensesCategory = _con.ExpensesCategory
                    .Select(x => new SelectListItem
                    {
                        Value = x.Id.ToString(),
                        Text = x.Name // or whatever the category name property is
                    })
                    .ToList()
            };

            return View(viewModel);
        }


        [HttpPost]
        public async Task<IActionResult> CreatePost(ExpensesCreateViewModel model, int objectId)
        {

            TempData["CurrentObjectId"] = objectId;

            if (ModelState.IsValid)
            {
                var expense = new Expenses
                {
                    ExpensesCategoryId = model.ExpensesCategoryId,
                    PaymentTyp = model.SelectedPayment,
                    Amount = model.Amount,
                    Descripton = model.Description,
                    IsPaid = model.IsPaid ?? false,
                    Date = model.Date
                };
                _con.Expenses.Add(expense);
                await _con.SaveChangesAsync();

                return RedirectToAction("GetExpenses");
            }

            // Re-populate the dropdown in case of invalid model
            model.ExpensesCategory = _con.ExpensesCategory
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = x.Name
                }).ToList();

            return View("Create", model);
        }


        [HttpPost]
        public IActionResult Edit(
            int id,
            string name,
            Decimal amount,
            DateTime date,
            int categoryId,
            bool isPaid,
            int objectId)
        {

            TempData["CurrentObjectId"] = objectId;

            try
            {
                Expenses expenses = this._con.Expenses.FirstOrDefault<Expenses>((Expression<Func<Expenses, bool>>)(e => e.Id == id));
                if (expenses == null)
                    return (IActionResult)this.Json((object)new
                    {
                        success = false,
                        message = "Shpenzimi nuk u gjet!"
                    });
                expenses.Descripton = name;
                expenses.Amount = amount;
                expenses.Date = date;
                expenses.ExpensesCategoryId = categoryId;
                expenses.IsPaid = isPaid;
                this._con.SaveChanges();
                return (IActionResult)this.Json((object)new
                {
                    success = true,
                    message = "Shpenzimi u përditësua me sukses!"
                });
            }
            catch (Exception ex)
            {
                return (IActionResult)this.Json((object)new
                {
                    success = false,
                    message = ("Ndodhi një gabim: " + ex.Message)
                });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id, int objectId)
        {

            TempData["CurrentObjectId"] = objectId;

            ExpensesController expensesController = this;
            Expenses async = await expensesController._con.Expenses.FindAsync((object)id);
            if (async == null)
                return (IActionResult)expensesController.NotFound();
            expensesController._con.Expenses.Remove(async);
            int num = await expensesController._con.SaveChangesAsync();
            return (IActionResult)expensesController.Ok();
        }
    }
 }
