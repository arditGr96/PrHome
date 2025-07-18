using System.Collections.Generic;
using System.Diagnostics;
using System.Linq.Expressions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PrHome.Data;
using PrHome.Models;
using PrHome.ViewModels;

namespace PrHome.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly PrHomeDbContext _con;

        public HomeController(ILogger<HomeController> logger, PrHomeDbContext con)
        {
            this._con = con;
            this._logger = logger;
        }

        public IActionResult Index(int objectId)
        {

            TempData["CurrentObjectId"] = objectId;

            int product = this._con.Product.Count<Product>();
            int client = this._con.Clients.Count<Client>();
            int invoices = this._con.Invoices.Count<Invoice>((Expression<Func<Invoice, bool>>)(x => !x.IsPaid));
            int currentYear = DateTime.Now.Year;
            var paymetSum = _con.PaymentPlan.Sum(x => x.ShumaEPaguar);
            var expensesSum = _con.Expenses.Where(x=>x.IsPaid==true).Sum(x => x.Amount);
           
            return View(new HomeViewModel()
            {
                Building = product,
                Resident = client,
                Invoices = invoices,
                Amount = paymetSum.HasValue ? paymetSum.Value : 0,
                Expenses = expensesSum
            });
        }


    }
}
