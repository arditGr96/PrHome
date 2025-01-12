using PrHome.Models;

namespace PrHome.ViewModels
{
    public class InvoiceDetailsViewModel
    {
        public Invoice? Invoice { get; set; } // Holds the details of a single invoice
        public List<PaymentPlan>? PaymentPlans { get; set; }
        public int ChipCount{get; set; }
    }

}
