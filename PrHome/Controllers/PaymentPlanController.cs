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
                        .Include(x=>x.Services)
                        .Include(x=>x.Payment)
                        .Where(x => x.InvoiceId == id)
                        .Select(x => new PaymentPlanVm
                        {
                            Id = x.Id,
                            ShumaEPaguar = x.ShumaEPaguar,
                            DataEPageses = x.InsertedOn.HasValue ? x.InsertedOn.Value.ToString("dd/MM/yyyy") : "",
                            LlojiIPageses = x.LlojiIPagesës.HasValue ? x.LlojiIPagesës.Value.ToString() : null,
                            Pronari = x.Invoice.Clients.Pronari,
                            QeraMarresi = x.Invoice.Clients.QeraMarresi,
                            Banesa = $"{x.Invoice.Products.Bloku}-{x.Invoice.Products.NrBaneses}-{x.Invoice.Products.Kati}",
                            IsPaid = x.IsPaid,
                            Statusi=x.Invoice.Status.Name,
                            StartDate = x.StartDate,
                            ServiceName=x.Services.Name,
                            PaymentCategory=x.Payment.Kategoria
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


        public async Task<IActionResult> InsertSum(
            int selectedBuildId,
            int monthNr,
            DateTime paymentDate,
            List<string> paymentType,
            List<int> selectedPaymentId,
            List<int> selectedServiceId)
        {
            try
            {
                // Ensure lists are aligned
                if (paymentType.Count != selectedPaymentId.Count || paymentType.Count != selectedServiceId.Count)
                    return BadRequest("Listat nuk përputhen në gjatësi.");

                var invoiceId = await _con.Invoices
                    .Where(x => x.ProductId == selectedBuildId && x.IsPaid == false)
                    .Select(x => x.Id)
                    .FirstOrDefaultAsync();

                if (invoiceId == 0)
                    return BadRequest("Fatura nuk u gjet.");

                for (int i = 0; i < paymentType.Count; i++)
                {
                    int paymentId = selectedPaymentId[i];
                    string type = paymentType[i];
                    int serviceId = selectedServiceId[i];

                    var paymentAmount = await _con.Payments
                        .Where(x => x.Id == paymentId)
                        .Select(x => x.Shuma)
                        .FirstOrDefaultAsync();

                    var plan = new PaymentPlan
                    {
                        InvoiceId = invoiceId,
                        LlojiIPagesës = Enum.TryParse<PaymentTyp>(type, out var parsedType) ? parsedType : null,
                        ShumaEPaguar = paymentAmount,
                        IsPaid = true,
                        IsDone = false,
                        StartDate = paymentDate,
                        InsertedOn = DateTime.Now,
                        PaymentId = paymentId
                    };

                    _con.PaymentPlan.Add(plan);
                }

                await _con.SaveChangesAsync();

                return RedirectToAction("GetInvoice", "Invoice");
            }
            catch (Exception e)
            {
                return StatusCode(500, "Internal server error: " + e.Message);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _con.PaymentPlan.FindAsync(id);
            if (item != null)
            {
                _con.PaymentPlan.Remove(item);
                await _con.SaveChangesAsync();
                return Ok();
            }
            return NotFound();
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

            //var getShuma = await _con.Payments
            //    .Where(x => x.Id == invoice.PaymentId)
            //    .Select(x => x.Shuma)
            //    .FirstOrDefaultAsync();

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


            invoice.StartDate = startDate;
            invoice.EndDate = endDate;

            _con.Invoices.Update(invoice);

            await _con.SaveChangesAsync();

            var updatedPaymentPlans = await _con.PaymentPlan
                .Where(x => x.InvoiceId == invoiceId)
                .ToListAsync();

            return RedirectToAction("GetInvoice", "Invoice"); // Return a partial view with updated plans
        }



    }
}
