using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PrHome.Data;
using PrHome.Models;
using PrHome.ViewModels;
using System.Linq.Expressions;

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
            InvoiceController invoiceController = this;
            if (!startDate.HasValue || !endDate.HasValue)
            {
                startDate = new DateTime?(new DateTime(DateTime.Now.Year, 1, 1));
                endDate = new DateTime?(new DateTime(DateTime.Now.Year, 12, 31 /*0x1F*/));
            }
            else
            {
                DateTime dateTime = startDate.Value;
                int year1 = dateTime.Year;
                dateTime = startDate.Value;
                int month1 = dateTime.Month;
                dateTime = startDate.Value;
                int year2 = dateTime.Year;
                dateTime = startDate.Value;
                int month2 = dateTime.Month;
                int day1 = DateTime.DaysInMonth(year2, month2);
                startDate = new DateTime?(new DateTime(year1, month1, day1));
                dateTime = endDate.Value;
                int year3 = dateTime.Year;
                dateTime = endDate.Value;
                int month3 = dateTime.Month;
                dateTime = endDate.Value;
                int year4 = dateTime.Year;
                dateTime = endDate.Value;
                int month4 = dateTime.Month;
                int day2 = DateTime.DaysInMonth(year4, month4);
                endDate = new DateTime?(new DateTime(year3, month3, day2));
            }

            var invoices = await _con.Invoices
             .Include(i => i.Products)
             .Include(i => i.Clients)
             .Include(i => i.Status)
             .GroupJoin(
                 _con.PaymentPlan.Include(p => p.Payment),
                 invoice => invoice.Id,
                 payment => payment.InvoiceId,
                 (invoice, payments) => new { Invoice = invoice, Payments = payments }
             )
             .ToListAsync();

            var invoiceDetails = invoices.Select(x =>
            {
                var paidPayments = x.Payments
                    .Where(p => p.IsPaid)
                    .OrderByDescending(p => p.StartDate)
                    .ToList();

                var lastPaid = paidPayments
                        .FirstOrDefault();

                DateTime lastPaidDate = lastPaid?.StartDate ?? x.Invoice.StartDate;

                DateTime firstUnpaidMonth = new DateTime(lastPaidDate.Year, lastPaidDate.Month, 1).AddMonths(1);
                DateTime now = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);

                int monthsDue = ((now.Year - firstUnpaidMonth.Year) * 12 + now.Month - firstUnpaidMonth.Month + 1);
                if (monthsDue < 0) monthsDue = 0;

                float monthlyPayment = lastPaid?.Payment?.Shuma ?? 0;
                float expectedAmount = monthsDue * monthlyPayment;
                float totalPaid = x.Payments.Sum(p => p.ShumaEPaguar ?? 0);
                float amountDue = expectedAmount - totalPaid;

                return new InvoiceDetailsViewModel
                {
                    InvoiceId = x.Invoice.Id,
                    PaymentPlanId = lastPaid?.Id ?? 0,
                    ProductId = x.Invoice.ProductId,
                    BuildName = $"{x.Invoice.Products.Bloku}/{x.Invoice.Products.Kati}/{x.Invoice.Products.NrBaneses}/{x.Invoice.Products.Siperfaqja}",
                    ClientName = x.Invoice.Clients.Pronari,
                    StatusName = x.Invoice.Status.Name,
                    LastPaymentCategory = lastPaid?.Payment?.Kategoria ?? string.Empty,
                    StartDate = x.Invoice.StartDate,
                    LastPaymentDate = lastPaidDate,
                    TotalPayed = totalPaid,
                    TotalDue = expectedAmount
                };
            }).ToList();

            return View(invoiceDetails);

        }



        [HttpGet]
        public IActionResult Create()
        {
            return (IActionResult)this.View((object)new InvoiceViewModel()
            {
                Payments = this._con.Payments.ToList<Payment>().Select<Payment, SelectListItem>((Func<Payment, SelectListItem>)(x =>
                {
                    return new SelectListItem()
                    {
                        Value = x.Id.ToString(),
                        Text = $"{x.Kategoria}-{x.MetraKatror} : {x.Shuma}E"
                    };
                })),
                Status = this._con.Status.ToList<Status>().Select<Status, SelectListItem>((Func<Status, SelectListItem>)(x => new SelectListItem()
                {
                    Value = x.Id.ToString(),
                    Text = x.Name ?? ""
                })),
                Products = this._con.Product.ToList<Product>().Select<Product, SelectListItem>((Func<Product, SelectListItem>)(x =>
                {
                    return new SelectListItem()
                    {
                        Value = x.Id.ToString(),
                        Text = $"{x.Bloku}-{x.NrBaneses}-{x.Kati}"
                    };
                })),
                Clients = this._con.Clients.ToList<Client>().Select<Client, SelectListItem>((Func<Client, SelectListItem>)(x => new SelectListItem()
                {
                    Value = x.Id.ToString(),
                    Text = x.Pronari ?? ""
                }))
            });
        }

        [HttpPost]
        public async Task<IActionResult> CreatePost(
          int selectedProduct,
          int selectedStatus,
          int selectedClient,
          DateTime startDate,
          DateTime endDate)
        {
            InvoiceController invoiceController = this;
         
            int totalMonths = (endDate.Year - startDate.Year) * 12 + endDate.Month - startDate.Month + 1;
           
            Invoice newInvoice = new Invoice()
            {
                ProductId = selectedProduct,
                ClientId = selectedClient,
                StatusId = selectedStatus,
                StartDate = startDate,
                EndDate = endDate
            };
            invoiceController._con.Invoices.Add(newInvoice);
            int num2 = await invoiceController._con.SaveChangesAsync();
            int id = newInvoice.Id;
            DateTime dateTime = startDate;
            for (int index = 0; index < totalMonths; ++index)
            {
                dateTime.AddMonths(1).AddDays(-1.0);
                PaymentPlan entity = new PaymentPlan()
                {
                    InvoiceId = id,
                    StartDate = dateTime,
                    ShumaEPaguar = new float?(0.0f)
                };
                invoiceController._con.PaymentPlan.Add(entity);
                dateTime = dateTime.AddMonths(1);
            }
            int num3 = await invoiceController._con.SaveChangesAsync();
            return (IActionResult)invoiceController.RedirectToAction("GetInvoice");
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            InvoiceController invoiceController = this;
            Invoice async = await invoiceController._con.Invoices.FindAsync((object)id);
            if (async == null)
                return (IActionResult)invoiceController.NotFound();
            invoiceController._con.Invoices.Remove(async);
            int num = await invoiceController._con.SaveChangesAsync();
            return (IActionResult)invoiceController.Ok();
        }



    }
}
