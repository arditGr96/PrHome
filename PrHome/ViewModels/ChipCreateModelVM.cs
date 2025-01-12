namespace PrHome.ViewModels
{
    public class ChipCreateModelVM
    {
            public int Id { get; set; }
            public string? NumriSerik { get; set; }
            public string? Pershkrimi { get; set; }
            public int? ProductId { get; set; }
            public bool IsActive { get; set; }
            public bool IsPaid { get; set; }
    }
}
