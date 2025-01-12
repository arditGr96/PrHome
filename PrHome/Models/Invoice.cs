using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PrHome.Models
{

    public class Invoice
    {
        [Key]
        public int Id { get; set; }

        public int ProductId { get; set; }
        [ForeignKey (nameof (ProductId))]
        public Product Products{ get; set; }

        public int ClientId { get; set; }
        [ForeignKey(nameof(ClientId))]
        public Client Clients{ get; set; }

        public int PaymentId{ get; set; }
        [ForeignKey(nameof(PaymentId))]
        public Payment Payment { get; set; }

        public int StatusId { get; set; }
        [ForeignKey(nameof(StatusId))]
        public Status Status { get; set; }

        public float Shuma { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate{ get; set; }
    }

    
}
