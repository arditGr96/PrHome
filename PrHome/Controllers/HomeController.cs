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

        public IActionResult Index()
        {
            int product = this._con.Product.Count<Product>();
            int client = this._con.Clients.Count<Client>();
            int invoices = this._con.Invoices.Count<Invoice>((Expression<Func<Invoice, bool>>)(x => !x.IsPaid));
            Decimal expenses = this._con.Expenses.Where<Expenses>((Expression<Func<Expenses, bool>>)(x => x.IsPaid)).Sum<Expenses>((Expression<Func<Expenses, Decimal>>)(x => x.Amount));
           
            int currentYear = DateTime.Now.Year;

            List<KeyValuePair<string, decimal>> list1 = this._con.PaymentPlan
                .Where(x => x.IsPaid && x.StartDate.Year == currentYear)
                .GroupBy(x => new
                {
                    Year = x.StartDate.Year,
                    Month = x.StartDate.Month
                })
                .Select(g => new
                {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    TotalAmount = g.Sum(x => x.ShumaEPaguar ?? 0) // Handle nullable value type
                })
                .ToList()
                .Select(g => new KeyValuePair<string, decimal>(
                    $"{g.Month:00}-{g.Year}",
                    Convert.ToDecimal(g.TotalAmount)
                ))
                .OrderBy(x => x.Key)
                .ToList();

            List<KeyValuePair<string, decimal>> list2 = this._con.Expenses
                .Where(x => x.IsPaid && x.Date.Year == currentYear)
                .GroupBy(x => new
                {
                    Year = x.Date.Year,
                    Month = x.Date.Month
                })
                .Select(g => new
                {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    TotalAmount = g.Sum(x => x.Amount)
                })
                .ToList()
                .Select(g => new KeyValuePair<string, decimal>(
                    $"{g.Month:00}-{g.Year}",
                    g.TotalAmount
                ))
                .OrderBy(x => x.Key)
                .ToList();


            List<string> list3 = list1.Select(x => x.Key).ToList();
            List<decimal> list4 = list1.Select(x => x.Value).ToList();
            List<string> list5 = list2.Select(x => x.Key).ToList();
            List<decimal> list6 = list2.Select(x => x.Value).ToList();

            return View(new HomeViewModel()
            {
                Building = product,
                Resident = client,
                Invoices = invoices,
                Amount = list4.Sum(),
                Expenses = expenses,
                IncomeLabels = list3,
                IncomeValues = list4,
                ExpensesLabels = list5,
                ExpensesValues = list6
            });
        }


    }
}
