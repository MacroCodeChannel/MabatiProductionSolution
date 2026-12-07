namespace MabatiProductionSolution.Models
{
    public class SaleAgent:UserCreationActivity
    {
        public int Id { get; set; }
        public string AgentCode { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PhoneNumber { get; set; }
        public string EmailAddress { get; set; }
        public string Address { get; set; }
        public string PINNumber { get; set; }
        public string NationalIdNumber { get; set; }
        public string FullName => $"{FirstName} {LastName}";
        public int GenderId { get; set; }
        public SystemCodeDetail Gender { get; set; }
        public bool IsActive { get; set; }
        public int StatusId { get; set; }
        public SystemCodeDetail Status { get; set; }
    }
}
