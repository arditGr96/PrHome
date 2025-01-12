using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PrHome.Data;
using PrHome.Models;
using PrHome.ViewModels;

namespace PrHome.Controllers
{
    [Authorize]
    public class PaymentPlanController : Controller
    {

        private readonly PrHomeDbContext _con;

        public PaymentPlanController(PrHomeDbContext con)
        {
            _con = con;
        }

        public async Task<IActionResult> Index(int id)
        {
            try
            {
                var paymentPlan = await _con.PaymentPlan
                        .Include(x => x.Invoice)
                        .Include(x => x.Invoice.Clients)
                        .Include(x => x.Invoice.Products)
                        .Include(x => x.Invoice.Status)
                        .Where(x => x.InvoiceId == id)
                        .Select(x => new PaymentPlanVm
                        {
                            Id = x.Id,
                            ShumaEPaguar = x.ShumaEPaguar,
                            DataEPageses = x.InsertedOn,
                            LlojiIPageses = x.LlojiIPagesës.HasValue ? x.LlojiIPagesës.Value.ToString() : null,
                            Pronari = x.Invoice.Clients.Pronari,
                            QeraMarresi = x.Invoice.Clients.QeraMarresi,
                            Banesa = $"{x.Invoice.Products.Bloku}-{x.Invoice.Products.NrBaneses}-{x.Invoice.Products.Kati}",
                            IsPaid = x.IsPaid,
                            Statusi=x.Invoice.Status.Name,
                            Shuma = x.Shuma,
                            StartDate = x.StartDate
                        })
                        .ToListAsync();
                    

                return PartialView("Partial/_PaymentPlanModal", paymentPlan);
            }
            catch (Exception ex)
            {

                return StatusCode(500, "Internal server error: " + ex.Message);
            }
        }

        public async Task<IActionResult> GetPayment(int invoiceId)
        {
            try
            {
                var paymentPlan = await _con.PaymentPlan
                    .Where(x => x.InvoiceId == invoiceId)
                    .Select(x => new PaySumVm
                    {
                        InvoiceId=x.InvoiceId,
                        Shuma = x.ShumaEPaguar.Value,
                        LlojiIPageses = (PaymentTyp?)x.LlojiIPagesës,
                    })
                    .FirstOrDefaultAsync();

                return PartialView("Partial/_PayPlanModal", paymentPlan);
            }
            catch (Exception e)
            {
                return StatusCode(500, "Internal server error: " + e.Message);
            }
        }


        public async Task<IActionResult> InsertSum(int invoiceId, int paymentTyp, float sum)
        {
            try
            {
                // Retrieve unpaid payment plans for the specified invoice
                var unpaidPaymentPlans = await _con.PaymentPlan
                    .Where(x =>x.InvoiceId== invoiceId && x.IsPaid == false)
                    .OrderBy(x => x.Id) // Optional: order by Id or another column if necessary
                    .ToListAsync();

                if (!unpaidPaymentPlans.Any())
                    return NotFound("Pagesa nuk u plotesua");

                if (!Enum.IsDefined(typeof(PaymentTyp), paymentTyp))
                    return BadRequest("Lloji i pagesës gabim");

                foreach (var paymentPlan in unpaidPaymentPlans)
                {
                    float remainingAmount = paymentPlan.Shuma - (paymentPlan.ShumaEPaguar ?? 0);
                    if (sum <= 0) break; 

                    if (sum >= remainingAmount)
                    {
                        // Full payment for this row
                        paymentPlan.ShumaEPaguar = paymentPlan.Shuma; 
                        paymentPlan.IsPaid = true; 
                        sum -= remainingAmount; 
                    }
                    else
                    {
                        // Partial payment for this row
                        paymentPlan.ShumaEPaguar += sum; // Add the remaining sum to the paid amount
                        sum = 0; // The sum is fully applied
                    }

                    // Update the payment type
                    paymentPlan.LlojiIPagesës = (PaymentTyp)paymentTyp;
                    paymentPlan.InsertedOn = DateTime.Now;

                    _con.PaymentPlan.Update(paymentPlan);
                }

                await _con.SaveChangesAsync();

                return RedirectToAction("GetInvoice", "Invoice");
            }
            catch (Exception e)
            {
                return StatusCode(500, "Internal server error: " + e.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> LoadPayPlanStartAndEndDatePartial(int invoiceId)
        {
            var paymentPlans = await _con.PaymentPlan
                .Where(x => x.InvoiceId == invoiceId)
                .Select(x => x.StartDate)
                .ToListAsync();

            var firstPlan = paymentPlans.FirstOrDefault();
            var lastPlan = paymentPlans.LastOrDefault();

            var model = new PayPlanStartAndEndDateVM()
            {
                StartDate = firstPlan,
                EndDate = lastPlan,
                InvoiceId = invoiceId // Ensure you're passing the InvoiceId to the view model
            };

            return PartialView("Partial/_PayPlanStartAndEndDate", model);
        }


        [HttpPost]
        public async Task<IActionResult> UpdatePayPlanStartAndEndDatePartial(
            int invoiceId, DateTime startDate, DateTime endDate)
        {
            // Retrieve all payment plans for the specified invoice
            var paymentPlans = await _con.PaymentPlan
                .Where(x => x.InvoiceId == invoiceId)
                .OrderBy(x => x.StartDate)
                .ToListAsync();
            // Update the invoice based on the new startDate and endDate
            var invoice = await _con.Invoices.Where(x => x.Id == invoiceId).FirstOrDefaultAsync();

            var getShuma = await _con.Payments
                .Where(x => x.Id == invoice.PaymentId)
                .Select(x => x.Shuma)
                .FirstOrDefaultAsync();

            if (paymentPlans == null || !paymentPlans.Any())
            {
                return NotFound("No payment plans found for the given invoice.");
            }

            var firstPlan = paymentPlans.FirstOrDefault();
            var lastPlan = paymentPlans.LastOrDefault();

            // Ensure firstPlan is not null
            if (firstPlan != null)
            {
                firstPlan.StartDate = startDate;
            }

            if (lastPlan != null && endDate > lastPlan.StartDate)
            {
                DateTime newStartDate = lastPlan.StartDate.AddDays(1);
                while (newStartDate <= endDate)
                {
                    _con.PaymentPlan.Add(new PaymentPlan
                    {
                        InvoiceId = invoiceId,
                        StartDate = newStartDate.AddMonths(1).AddDays(-1), 
                        Shuma = getShuma,
                        ShumaEPaguar = 0
                    });
                    newStartDate = newStartDate.AddMonths(1);
                }
            }
            else if (lastPlan != null && endDate < lastPlan.StartDate)
            {
                var plansToDelete = paymentPlans
                    .Where(x => x.StartDate >= endDate.AddDays(1))
                    .ToList();
                _con.PaymentPlan.RemoveRange(plansToDelete);
            }

            

            int totalMonths = ((endDate.Year - startDate.Year) * 12) + endDate.Month - startDate.Month + 1;

            var totalShuma = getShuma * totalMonths;

            invoice.StartDate = startDate;
            invoice.EndDate = endDate;
            invoice.Shuma = totalShuma;

            _con.Invoices.Update(invoice);

            await _con.SaveChangesAsync();

            var updatedPaymentPlans = await _con.PaymentPlan
                .Where(x => x.InvoiceId == invoiceId)
                .ToListAsync();

            return RedirectToAction("GetInvoice", "Invoice"); // Return a partial view with updated plans
        }



    }
}
