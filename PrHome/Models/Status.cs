using System.ComponentModel.DataAnnotations;

namespace PrHome.Models
{
    public class Status
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
    }
}
