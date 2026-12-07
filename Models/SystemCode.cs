namespace MabatiProductionSolution.Models
{
    public class SystemCode: UserCreationActivity
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
    
    }
}
