namespace PrHome.ViewModels
{
    public class PaymentPlanVm
    {
        
      public int Id { get; set; }
      public float? ShumaEPaguar { get; set; }
      public float? Shuma{ get; set; }
      public string DataEPageses{ get; set; }
      public DateTime? StartDate { get; set; }
      public string LlojiIPageses { get; set; }
      public string Statusi { get; set; }
      public string? Pronari { get; set; }
      public string? QeraMarresi { get; set; }
      public string? Banesa { get; set; }
      public bool IsPaid{ get; set; }
      public string ServiceName{ get; set; }
      public string PaymentCategory{ get; set; }
    }
}
