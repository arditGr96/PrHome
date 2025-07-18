using PrHome.Models;

namespace PrHome.ViewModels
{
    public class InvoiceDetailsViewModel
    {
        public int InvoiceId { get; set; } 
        public int ProductId { get; set; } 
        public int PaymentPlanId { get; set; } 
        public string ClientName { get; set; }
        public string BuildName { get; set; }
        public string LastPaymentCategory { get; set; }
        public string StatusName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime? LastPaymentDate { get; set; }
        public float TotalPayed { get; set; }
        public float TotalDue { get; set; }
        public float TotalService { get; set; }

        public List<PaymentPlan>? PaymentPlans { get; set; }
        public int ChipCount{get; set; }
    }

}
