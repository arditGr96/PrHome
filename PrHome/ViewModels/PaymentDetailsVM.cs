namespace PrHome.ViewModels
{
    public class PaymentDetailsVM
    {
        public string PaymentType { get; set; }
        public string UnitNumber { get; set; }
        public string CustomerName { get; set; }
        public int MonthNr { get; set; }
        public float Amount { get; set; }
        public DateTime PaymentDate { get; set; }
        public List<int> SelectedServiceIds { get; set; }
        public List<ServiceLineItem> ServiceLineItems { get; set; }
        public int InvoiceNumber { get; set; }

        public string StartingMonth { get; set; }
        public string EndingMonth { get; set; }

        public int StartingYear { get; set; }
        public int EndingYear { get; set; }

        public string PaymentPeriod => MonthNr == 1 ? StartingMonth : $"{StartingMonth} - {EndingMonth}";
    }


    public class ServiceLineItem
    {
        public string ServiceName { get; set; } 
        public int Quantity { get; set; }
        public float Price { get; set; }
        public float Amount => Quantity * Price;
    }

}
