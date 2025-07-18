using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PrHome.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }
        public string Bloku { get; set; }
        public string NrBaneses { get; set; }
        public int Kati { get; set; }
        public float Siperfaqja { get; set; }

        public int? ObjectId { get; set; }
        [ForeignKey("ObjectId")]
        public Object Object { get; set; }

    }
}
