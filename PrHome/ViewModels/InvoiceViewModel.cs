using Microsoft.AspNetCore.Mvc.Rendering;

namespace PrHome.ViewModels
{
    public class InvoiceViewModel
    {
        public IEnumerable<SelectListItem> Payments { get; set; }

        public IEnumerable<SelectListItem> Status { get; set; }

        public IEnumerable<SelectListItem> Products { get; set; }

        public IEnumerable<SelectListItem> Clients { get; set; }

        public IEnumerable<SelectListItem>? Expenses { get; set; }

        public IEnumerable<SelectListItem>? ExpensesCategory { get; set; }
    }
}