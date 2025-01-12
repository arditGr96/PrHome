using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PrHome.Models
{

    public enum PaymentTyp
    {
        Kesh,
        Bankar
    }
    public class PaymentPlan
    {
        [Key]
        public int Id { get; set; }
        public int InvoiceId { get; set; }
        [ForeignKey("InvoiceId")] 
        public Invoice Invoice { get; set; }
        public float Shuma { get; set; }
        public PaymentTyp? LlojiIPagesës { get; set; }
        public float? ShumaEPaguar { get; set; }
        public bool IsPaid { get; set; } = false;
        public bool IsDone { get; set; } = false;
        public DateTime StartDate { get; set; }
        public DateTime? InsertedOn { get; set; }

    }
}
