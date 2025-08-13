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
            DateTime defaultStartDate = new DateTime(DateTime.Now.Year, 1, 1);
            DateTime defaultEndDate = new DateTime(DateTime.Now.Year, 12, 31);

            startDate ??= defaultStartDate;
            endDate ??= defaultEndDate;

            // Base query
            var query = _con.PaymentPlan
                .Where(x =>
                    (!categoryId.HasValue || x.LlojiIPagesës == (PaymentTyp?)categoryId.Value) &&
                    x.StartDate >= startDate && x.StartDate <= endDate);

            var paymentTypeTotals = await query
                .GroupBy(x => x.LlojiIPagesës)
                .Select(g => new PaymentSummaryViewModel
                {
                    Llojiipageses = g.Key ?? PaymentTyp.Kesh,
                    TotalAmount = g.Sum(x => x.ShumaEPaguar)
                })
                .ToListAsync();

            // Pagesat Mujore
            var monthlyTotals = await query
                .GroupBy(x => new { x.StartDate.Year, x.StartDate.Month })
                .Select(g => new MonthlyPaymentSummaryViewModel
                {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    TotalAmount = g.Sum(x => x.ShumaEPaguar)
                })
                .OrderBy(g => g.Year).ThenBy(g => g.Month)
                .ToListAsync();

            // Pagesat Vjetore
            var yearlyTotals = await query
                .GroupBy(x => x.StartDate.Year)
                .Select(g => new YearlyPaymentSummaryViewModel
                {
                    Year = g.Key,
                    TotalAmount = g.Sum(x => x.ShumaEPaguar)
                })
                .OrderBy(g => g.Year)
                .ToListAsync();

            var viewModel = new PaymentReportViewModel
            {
                PaymentTypeTotals = paymentTypeTotals,
                MonthlyTotals = monthlyTotals,
                YearlyTotals = yearlyTotals
            };

            ViewBag.PaymentTypes = Enum.GetValues(typeof(PaymentTyp))
                .Cast<PaymentTyp>()
                .Select(pt => new SelectListItem
                {
                    Value = ((int)pt).ToString(),
                    Text = pt.ToString()
                })
                .ToList();

            return View(viewModel);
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
