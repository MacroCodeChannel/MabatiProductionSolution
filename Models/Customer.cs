namespace MabatiProductionSolution.Models
{
    public class Customer:UserCreationActivity
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string PhoneNumber { get; set; }
        public string EmailAddress { get; set; }
        public string Address { get; set; }
        public string PINNumber { get; set; }
        public bool IsActive { get; set; }
        public int StatusId { get; set; }
        public SystemCodeDetail Status { get; set; }

    }
}
