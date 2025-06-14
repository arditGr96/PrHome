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
        public PaymentTyp? LlojiIPagesës { get; set; }
        public float? ShumaEPaguar { get; set; }
        public bool IsPaid { get; set; }
        public bool IsDone { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? InsertedOn { get; set; }

        public int PaymentId { get; set; }
        [ForeignKey("PaymentId")]
        public Payment Payment { get; set; }

        public int ServiceId { get; set; }
        [ForeignKey("ServiceId")]
        public Services Services { get; set; }
    }
}
