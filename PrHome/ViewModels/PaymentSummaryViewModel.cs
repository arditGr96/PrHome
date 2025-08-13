using PrHome.Models;

namespace PrHome.ViewModels
{
    public class PaymentSummaryViewModel
    {
        public PaymentTyp Llojiipageses { get; set; }
        public float? TotalAmount { get; set; }
    }

    public class MonthlyPaymentSummaryViewModel
    {
        public int Month { get; set; }
        public int Year { get; set; }
        public float? TotalAmount { get; set; }
    }

    public class YearlyPaymentSummaryViewModel
    {
        public int Year { get; set; }
        public float? TotalAmount { get; set; }
    }

    public class PaymentReportViewModel
    {
        public List<PaymentSummaryViewModel> PaymentTypeTotals { get; set; }
        public List<MonthlyPaymentSummaryViewModel> MonthlyTotals { get; set; }
        public List<YearlyPaymentSummaryViewModel> YearlyTotals { get; set; }
    }

}
