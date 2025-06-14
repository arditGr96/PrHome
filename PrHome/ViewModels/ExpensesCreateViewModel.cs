using Microsoft.AspNetCore.Mvc.Rendering;
using PrHome.Models;

namespace PrHome.ViewModels
{
    public class ExpensesCreateViewModel
    {
        public List<SelectListItem> ExpensesCategory { get; set; } = new List<SelectListItem>();

        // Optional: Add other properties if needed for binding
        public int ExpensesCategoryId { get; set; }
        public PaymentTyp SelectedPayment { get; set; }
        public decimal Amount { get; set; }
        public string? Description { get; set; }
        public bool? IsPaid { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;
    }

}
