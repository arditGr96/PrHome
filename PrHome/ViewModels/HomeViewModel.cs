namespace PrHome.ViewModels
{
    public class HomeViewModel
    {
        public int Building { get; set; }

        public int Resident { get; set; }

        public int Invoices { get; set; }

        public Decimal Amount { get; set; }

        public Decimal Expenses { get; set; }

        public List<string> IncomeLabels { get; set; } = new List<string>();

        public List<Decimal> IncomeValues { get; set; } = new List<Decimal>();

        public List<string> ExpensesLabels { get; set; } = new List<string>();

        public List<Decimal> ExpensesValues { get; set; } = new List<Decimal>();
    }
}
