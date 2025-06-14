using Microsoft.AspNetCore.Mvc.Rendering;

namespace PrHome.ViewModels
{
    public class PaymentVM
    {
        // Existing properties
        public List<SelectListItem> Service { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> Payment { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> Build { get; set; } = new List<SelectListItem>();
        public List<int> SelectedServiceIds { get; set; } = new List<int>();
        public List<int> SelectedPaymentIds { get; set; } = new List<int>();
        public int SelectedBuildId { get; set; }
        public string PaymentType { get; set; }
        public int MonthNumber { get; set; }

        public int StartingMonth { get; set; } = DateTime.Now.Month;
        public int StartingYear { get; set; } = DateTime.Now.Year;

        public DateTime? PaymentDate { get; set; }
        public string StartingMonthName => new DateTime(StartingYear, StartingMonth, 1).ToString("MMMM");
        public string EndingMonthName
        {
            get
            {
                var endDate = new DateTime(StartingYear, StartingMonth, 1).AddMonths(MonthNumber - 1);
                return endDate.ToString("MMMM yyyy");
            }
        }
    }


}
