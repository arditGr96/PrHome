using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PrHome.Models
{
    public class Payment
    {
        [Key]
        public int Id { get; set; }
        public string Kategoria { get; set; }
        public string MetraKatror { get; set; }

        public float Shuma { get; set; }
    }
}
