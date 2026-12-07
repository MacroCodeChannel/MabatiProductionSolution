namespace MabatiProductionSolution.Models
{
    public class UserCreationActivity: UserModificationActivity
    {
        public DateTime CreatedOn { get; set; }
        public string CreatedById { get; set; }
        public ApplicationUser CreatedBy { get; set; }
    }

    public class UserModificationActivity
    {
        public DateTime? ModifiedOn { get; set; }
        public string? ModifiedById { get; set; }
        public ApplicationUser? ModifiedBy { get; set; }
    }
}
