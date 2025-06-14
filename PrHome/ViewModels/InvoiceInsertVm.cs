namespace PrHome.ViewModels
{
    public class InvoiceInsertVm
    {
        public int SelectedPayment { get; set; }

        public int SelectedProduct { get; set; }

        public int SelectedStatus { get; set; }

        public int SelectedClient { get; set; }

        public float Shuma { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }
    }
}
