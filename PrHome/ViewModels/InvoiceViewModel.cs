using Microsoft.AspNetCore.Mvc.Rendering;

namespace PrHome.ViewModels
{
    public class InvoiceViewModel
    {
        public IEnumerable<SelectListItem> Payments { get; set; }
        public IEnumerable<SelectListItem> Status { get; set; }
        public IEnumerable<SelectListItem> Products { get; set; }
        public IEnumerable<SelectListItem> Clients { get; set; }
    }


    public class InvoiceInsertVm
    {
        public int SelectedPayment { get; set; }
        public int SelectedProduct { get; set; }
        public int SelectedStatus { get; set; }
        public int SelectedClient { get; set; }

        // Properties for Invoice fields
        public float Shuma { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }
}