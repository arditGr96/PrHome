using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NPOI.OpenXmlFormats.Dml.Diagram;
using NPOI.SS.Formula.Functions;
using PrHome.Data;
using PrHome.Models;
using PrHome.ViewModels;
using System.Linq;

namespace PrHome.Controllers
{
    [Authorize]
    public class PaymentController : Controller
    {


        private readonly PrHomeDbContext _con;

        public PaymentController(PrHomeDbContext con)
        {
            _con = con;
        }

        public async Task<IActionResult> GetPayment()
        {
            var getPayment = _con.Payments
                .Include(x=>x.Services)
                .Where(x=>x.IsActive ==true)
                .ToList();

            return View(getPayment);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var viewModel = new PaymentCreateViewModel
            {
                Service = await _con.Services
                    .Select(x => new SelectListItem
                    {
                        Value = x.Id.ToString(),
                        Text = x.Name
                    })
                    .ToListAsync()
            };

            return View(viewModel);
        }


        [HttpPost]
        public async Task<IActionResult> Create(PaymentCreateViewModel model)
        {
            var serviceExists = await _con.Services.AnyAsync(s => s.Id == model.SelectedServiceId);
            if (!serviceExists)
            {
                ModelState.AddModelError("SelectedServiceId", "Kategoria e shpenzimit nuk ekziston.");
                model.Service = await _con.Services
                    .Select(x => new SelectListItem
                    {
                        Value = x.Id.ToString(),
                        Text = x.Name
                    }).ToListAsync();
                return View(model);
            }

            var payment = new Payment
            {
                ServiceId = model.SelectedServiceId,
                Kategoria = model.Kategoria ?? "",  
                MetraKatror = model.MetraKatror ?? "",
                Shuma = model.Shuma,
                IsActive = true
                
            };

            await _con.Payments.AddAsync(payment);
            await _con.SaveChangesAsync();

            return RedirectToAction("GetPayment", "Payment");
        }







        [HttpPost]
        public async Task<IActionResult> Edit(int id, string kategoria, string meterKatror, float shuma)
        {
            // Retrieve the payment from the database
            var payment = await _con.Payments.FirstOrDefaultAsync(x => x.Id == id);

            if (payment == null)
            {
                return NotFound();
            }

            // Update the payment fields
            payment.Kategoria = kategoria;
            payment.MetraKatror = meterKatror;
            payment.Shuma = shuma;

            // Save changes to the database
            _con.Payments.Update(payment);
            await _con.SaveChangesAsync();

            return Ok(payment);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var payment = await _con.Payments.FindAsync(id);

            if (payment == null)
            {
                return NotFound();
            }

            payment.IsActive = false;

            _con.Payments.Update(payment);
            await _con.SaveChangesAsync();

            return Ok();
        }




        [HttpGet]
        public async Task<IActionResult> Payment()
        {
            var viewModel = new PaymentVM
            {
                Payment = _con.Payments
                    .Select(x => new SelectListItem
                    {
                        Value = x.Id.ToString(),
                        Text = $"{x.Kategoria} - {x.Shuma}"
                    })
                    .ToList(),
                Build = _con.Product
                    .Select(x => new SelectListItem
                    {
                        Value = x.Id.ToString(),
                        Text = x.NrBaneses
                    })
                    .ToList(),
                Service = _con.Services
                .Select(x => new SelectListItem
                {
                Value = x.Id.ToString(),
                Text = x.Name
            })
            .ToList()
            };
            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> PrintInvoicePartial(
             int selectedBuildId,
             int monthNr,
             int startingMonth, 
             int startingYear,  
             string paymentType,
             List<int> selectedPaymentId,
             List<int> selectedServiceId)
        {
            try
            {
                // Calculate the actual payment date based on starting month and monthNr
                DateTime calculatedPaymentDate = CalculatePaymentDate(startingMonth, startingYear, monthNr);

                var product = await _con.Product.FirstOrDefaultAsync(x => x.Id == selectedBuildId);
                if (product == null)
                    return NotFound("Product not found");

                if (selectedPaymentId == null || !selectedPaymentId.Any())
                    return BadRequest("No payment IDs selected");

                var lastPaymentId = await _con.PaymentPlan
                    .OrderByDescending(x => x.Id)
                    .Select(x => x.Id)
                    .FirstOrDefaultAsync();

                var invoice = await _con.Invoices.FirstOrDefaultAsync(x => x.ProductId == product.Id);
                var client = invoice != null
                    ? await _con.Clients.FirstOrDefaultAsync(x => x.Id == invoice.ClientId)
                    : null;

                var serviceLineItems = new List<ServiceLineItem>();

                var services = await _con.Services
                    .Where(x => selectedServiceId.Contains(x.Id))
                    .ToListAsync();

                var payments = await _con.Payments
                    .Where(p => selectedPaymentId.Contains(p.Id))
                    .ToListAsync();

                foreach (var payment in payments)
                {
                    var matchedService = services.FirstOrDefault(s => s.Id == payment.ServiceId);
                    var matchedSum = payments
                        .Select(x => new { x.Shuma, x.ServiceId })
                        .FirstOrDefault(x => x.ServiceId == matchedService.Id);
                    if (matchedService != null)
                    {
                        serviceLineItems.Add(new ServiceLineItem
                        {
                            ServiceName = matchedService.Name,
                            Quantity = monthNr,
                            Price = matchedSum.Shuma
                        });
                    }
                }

                var totalAmount = serviceLineItems.Sum(x => x.Quantity * x.Price);

                var paymentDetails = new PaymentDetailsVM
                {
                    PaymentType = paymentType ?? "N/A",
                    UnitNumber = product.NrBaneses,
                    CustomerName = client?.Pronari ?? "N/A",
                    MonthNr = monthNr,
                    Amount = totalAmount,
                    PaymentDate = DateTime.Now, // Use calculated date
                    StartingMonth = GetMonthName(startingMonth),
                    StartingYear = startingYear,
                    EndingMonth = GetMonthName(calculatedPaymentDate.Month),
                    EndingYear = calculatedPaymentDate.Year,
                    SelectedServiceIds = selectedServiceId ?? new List<int>(),
                    ServiceLineItems = serviceLineItems,
                    InvoiceNumber = lastPaymentId
                };

                var result = await InsertSumInternalAsync(
                    selectedBuildId,
                    monthNr,
                    startingMonth,  // pass the original starting month here
                    startingYear,   // pass the original starting year here
                    paymentType,
                    selectedPaymentId,
                    selectedServiceId);


                return PartialView("Partial/_PaymentPartial", paymentDetails);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        private DateTime CalculatePaymentDate(int startingMonth, int startingYear, int monthsToAdd)
        {
            DateTime startDate = new DateTime(startingYear, startingMonth, 1);
            DateTime resultDate = startDate.AddMonths(monthsToAdd - 1); // -1 because if MonthNr is 1, we want the same month

            return resultDate;
        }
        private string GetMonthName(int month)
        {
            return new DateTime(2000, month, 1).ToString("MMMM");
        }

        private async Task<(bool Success, string Message)> InsertSumInternalAsync(
            int selectedBuildId,
            int monthNr,
            int startingMonth,
            int startingYear,
            string paymentType,
            List<int> selectedPaymentId,
            List<int> selectedServiceId)
        {
            try
            {
                var invoiceId = await _con.Invoices
                    .Where(x => x.ProductId == selectedBuildId && !x.IsPaid)
                    .Select(x => x.Id)
                    .FirstOrDefaultAsync();

                if (invoiceId == 0)
                    return (false, "Fatura nuk u gjet.");

                var payments = await _con.Payments
                    .Where(x => selectedPaymentId.Contains(x.Id))
                    .ToListAsync();

                for (int i = 0; i < monthNr; i++)
                {
                    
                    DateTime installmentDate = new DateTime(startingYear, startingMonth, 1).AddMonths(i);

                    foreach (var payment in payments)
                    {
                        var plan = new PaymentPlan
                        {
                            InvoiceId = invoiceId,
                            LlojiIPagesës = Enum.TryParse<PaymentTyp>(paymentType, out var parsedType) ? parsedType : null,
                            ShumaEPaguar = payment.Shuma,
                            IsPaid = true,
                            IsDone = false,
                            StartDate = installmentDate, 
                            InsertedOn = DateTime.Now,
                            PaymentId = payment.Id,
                            ServiceId = payment.ServiceId
                        };

                        _con.PaymentPlan.Add(plan);
                    }
                }

                await _con.SaveChangesAsync();
                return (true, "Pagesat u ruajtën me sukses.");
            }
            catch (Exception ex)
            {
                return (false, $"Gabim gjatë ruajtjes: {ex.Message}");
            }
        }




    }
}
