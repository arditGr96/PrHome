using System.ComponentModel.DataAnnotations;

namespace PrHome.Models
{
    public class Object
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
    }
}
