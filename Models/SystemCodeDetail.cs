namespace MabatiProductionSolution.Models
{
    public class SystemCodeDetail:UserCreationActivity
    {
        public int Id { get; set; }
        public int SystemCodeId { get; set; }
        public SystemCode SystemCode { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }

    }
}
