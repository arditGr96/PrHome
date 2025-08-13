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
    public class ReportController : Controller
    {

        private readonly PrHomeDbContext _con;

        public ReportController(PrHomeDbContext con)
        {
            _con = con;
        }


        [HttpGet]
        public async Task<IActionResult> GetPaymentType(int? categoryId, DateTime? startDate, DateTime? endDate)
        {
            // Set default start and end dates for the current year if not provided
            DateTime defaultStartDate = new DateTime(DateTime.Now.Year, 1, 1);
            DateTime defaultEndDate = new DateTime(DateTime.Now.Year, 12, 31);

            startDate ??= defaultStartDate;
            endDate ??= defaultEndDate;

            // Fetch data from PaymentPlan with optional filtering
            var result = await _con.PaymentPlan
                .Where(x =>
                    (!categoryId.HasValue || x.LlojiIPagesës == (PaymentTyp?)categoryId.Value) &&
                    x.StartDate >= startDate && x.StartDate <= endDate)
                .Select(x => new PaymentSummaryViewModel
                {
                    Llojiipageses = x.LlojiIPagesës,
                })
                .ToListAsync();


            ViewBag.PaymentTypes = Enum.GetValues(typeof(PaymentTyp))
                .Cast<PaymentTyp>()
                .Select(pt => new SelectListItem
                {
                    Value = ((int)pt).ToString(),
                    Text = pt.ToString()
                })
                .ToList();

            return View(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetCashFlow(DateTime? startDate, DateTime? endDate)
        {
          
            var paymentQuery = _con.PaymentPlan
                .Include(x => x.Invoice)
                .ThenInclude(i => i.Products)
                .AsQueryable();

            if (startDate.HasValue)
                paymentQuery = paymentQuery.Where(x => x.StartDate >= startDate.Value);

            if (endDate.HasValue)
                paymentQuery = paymentQuery.Where(x => x.StartDate <= endDate.Value);

            var payments = await paymentQuery
                .Select(x => new CashFlowViewModel
            {
                ProductName = x.Invoice.Products.Bloku,
                PaymentAmount = x.ShumaEPaguar,
                Payment = x.Payment.Shuma
           }).ToListAsync();

            var expensesQuery = _con.Expenses
                .Include(x => x.ExpensesCategory)
                .AsQueryable();

            if (startDate.HasValue)
                expensesQuery = expensesQuery.Where(x => x.Date >= startDate.Value);

            if (endDate.HasValue)
                expensesQuery = expensesQuery.Where(x => x.Date <= endDate.Value);

            var unpaid = expensesQuery.Where(x => x.IsPaid == true).Sum(x => x.Amount);
            var expenses = await expensesQuery.Select(x => new CashFlowViewModel
            {
                ExpensesSum = x.Amount,
                UnPaidExpensesSum =unpaid,
                ExpensesCategories = x.ExpensesCategory.Name
            }).ToListAsync();

            var model = new CashFlowCombinedViewModel
            {
                CashFlow = payments,
                Expenses = expenses
            };

            return View(model);
        }

    }
}
