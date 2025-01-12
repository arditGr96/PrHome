using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PrHome.Data;
using PrHome.Models;
using PrHome.ViewModels;

namespace PrHome.Controllers
{

    [Authorize]
    public class InvoiceController : Controller
    {
        private readonly PrHomeDbContext _con;

        public InvoiceController(PrHomeDbContext con)
        {
            _con = con;
        }

        public async Task<IActionResult> GetInvoice(DateTime? startDate, DateTime? endDate)
        {
            var getInvoices = await _con.Invoices
                .Include(x => x.Payment)
                .Include(x => x.Status)
                .Include(x => x.Products)
                .Include(x => x.Clients)
                .ToListAsync();

            var modelToReturn = new List<InvoiceDetailsViewModel>();

            foreach (var invoice in getInvoices)
            {
                var getPaymentPlans = await _con.PaymentPlan
                    .Where(pp => pp.InvoiceId == invoice.Id &&
                                 (!startDate.HasValue || pp.StartDate.Date >= startDate.Value.Date) &&
                                 (!endDate.HasValue || pp.StartDate.Date <= endDate.Value.Date))
                    .ToListAsync();


                var productId = invoice.Products?.Id;

                var chipCount = 0;
                if (productId != null)
                {
                    chipCount = await _con.Chip
                        .Where(x => x.ProductId == productId)
                        .CountAsync();
                }

                var invoiceWithPaymentPlans = new InvoiceDetailsViewModel
                {
                    Invoice = invoice,
                    PaymentPlans = getPaymentPlans,
                    ChipCount = chipCount // Set chip count for this product
                };

                modelToReturn.Add(invoiceWithPaymentPlans);
            }

            return View(modelToReturn);
        }




        [HttpGet]
        public IActionResult Create()
        {
            var details = new InvoiceViewModel();

            // Assign Payments
            details.Payments = _con.Payments.ToList()
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = $"{x.Kategoria}-{x.MetraKatror} : {x.Shuma}E"
                });

            // Assign Status (Corrected property)
            details.Status = _con.Status.ToList()
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = $"{x.Name}"
                });

            // Assign Products
            details.Products = _con.Product.ToList()
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = $"{x.Bloku}-{x.NrBaneses}-{x.Kati}"
                });

            // Assign Clients
            details.Clients = _con.Clients.ToList()
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = $"{x.Pronari}"
                });

            // Return the view with the populated model
            return View(details);
        }


        [HttpPost]
        public async Task<IActionResult> CreatePost(int selectedPayment, int selectedProduct, int selectedStatus, int selectedClient,
                                            DateTime startDate, DateTime endDate)
        {
            if (selectedPayment == null || selectedPayment == 0)
            {
                return RedirectToAction("Create");
            }

            // Get the Shuma (payment amount) for the selected payment
            var getShuma = await _con.Payments
                .Where(x => x.Id == selectedPayment)
                .Select(x => x.Shuma)
                .FirstOrDefaultAsync();

            // Calculate the total number of months between the start and end date
            int totalMonths = ((endDate.Year - startDate.Year) * 12) + endDate.Month - startDate.Month + 1;

            // Calculate the total Shuma (payment amount) for all months
            var totalShuma = getShuma * totalMonths;

            // Create the new Invoice
            var newInvoice = new Invoice
            {
                ProductId = selectedProduct,
                ClientId = selectedClient,
                PaymentId = selectedPayment,
                StatusId = selectedStatus,
                Shuma = totalShuma,
                StartDate = startDate,
                EndDate = endDate
            };
            _con.Invoices.Add(newInvoice);
            await _con.SaveChangesAsync(); // This will save the invoice and generate the Id

            int invoiceId = newInvoice.Id;

            DateTime currentStartDate = startDate;
            for (int i = 0; i < totalMonths; i++)
            {
                DateTime currentEndDate = currentStartDate.AddMonths(1).AddDays(-1);

                var newPaymentPlan = new PaymentPlan
                {
                    InvoiceId = invoiceId,
                    Shuma = getShuma,
                    StartDate = currentStartDate,
                    ShumaEPaguar = 0

                };

                _con.PaymentPlan.Add(newPaymentPlan);

                // Move to the next month
                currentStartDate = currentStartDate.AddMonths(1);
            }

            // Save all changes to the database
            await _con.SaveChangesAsync();

            return RedirectToAction("GetInvoice");
        }



        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var invoice = await _con.Invoices.FindAsync(id);

            if (invoice == null)
            {
                return NotFound();
            }

            _con.Invoices.Remove(invoice);
            await _con.SaveChangesAsync();

            return Ok();
        }



    }
}
