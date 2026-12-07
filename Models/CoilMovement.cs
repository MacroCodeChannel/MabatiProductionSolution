namespace MabatiProductionSolution.Models
{
    public class CoilMovement:UserCreationActivity
    {
        public long Id { get; set; }
        public int CoilId { get; set; }
        public Coil Coil { get; set; }
        public int ProductionId { get; set; }
        public Production Production { get; set; }
        public decimal WeightKg { get; set; }
    }
}
