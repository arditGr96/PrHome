using System.ComponentModel.DataAnnotations.Schema;

namespace PrHome.Models
{
    public class Expenses
    {
        public int Id { get; set; }

        public int ExpensesCategoryId { get; set; }

        [ForeignKey("ExpensesCategoryId")]
        public ExpensesCategory ExpensesCategory { get; set; }

        public Decimal Amount { get; set; }

        public string? Descripton { get; set; }

        public PaymentTyp? PaymentTyp { get; set; }

        public bool IsPaid { get; set; }

        public DateTime Date { get; set; }
    }
}
