using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PrHome.Models
{
    public class Chip
    {
        public int Id { get; set; }

        public string? NumriSerik { get; set; }

        public string? Pershkrimi { get; set; }

        public int? ProductId { get; set; }

        public bool IsActive { get; set; }

        public bool IsPaid { get; set; }

        public virtual Product? Product { get; set; }
    }

}
