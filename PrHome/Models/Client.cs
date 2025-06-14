using System.ComponentModel.DataAnnotations;

namespace PrHome.Models
{
    public class Client
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Pronari { get; set; }

        public string? QeraMarresi { get; set; }

        public string? TelNr { get; set; }

        public string? Email { get; set; }

    }
}
