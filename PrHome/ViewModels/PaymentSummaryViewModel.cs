using PrHome.Models;

namespace PrHome.ViewModels
{
    public class PaymentSummaryViewModel
    {
        public PaymentTyp? Llojiipageses { get; set; }
        public float? TotalSum { get; set; }
        public DateTime? Date { get; set; }
    }
}
