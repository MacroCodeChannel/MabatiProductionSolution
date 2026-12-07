namespace MabatiProductionSolution.Models
{
    public class Production: UserCreationActivity
    {
        public long Id { get; set; }
        public int CoilId { get; set; }
        public Coil Coil { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int OrderId { get; set; }
        public Order Order { get; set; }
        public int SheetsProduced { get; set; }
        public decimal? ConsumedWeightKg { get; set; }
        public decimal? WasteWeightKg { get; set; }
        public string? WastageReason { get; set; }
        public int StatusId { get; set; }
        public SystemCodeDetail Status { get; set; }
    }
}
