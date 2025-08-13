namespace PrHome.ViewModels
{
    public class CashFlowViewModel
    {
        public DateTime? PaymentDate { get; set; }
        public float? PaymentAmount { get; set; }
        public float? Payment { get; set; }
        public string? ProductName { get; set; }


        public string? ExpensesCategories { get; set; }
        public Decimal? ExpensesSum { get; set; }
        public Decimal? UnPaidExpensesSum { get; set; }
        public bool? IsPaid { get; set; }
        public string? Type { get; set; }
    }
}
