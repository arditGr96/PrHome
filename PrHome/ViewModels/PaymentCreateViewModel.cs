using Microsoft.AspNetCore.Mvc.Rendering;

namespace PrHome.ViewModels
{
    public class PaymentCreateViewModel
    {
        public List<SelectListItem> Service { get; set; }
        public int SelectedServiceId { get; set; } 
        public string Kategoria { get; set; }
        public string MetraKatror { get; set; }
        public float Shuma { get; set; }
    }

}
