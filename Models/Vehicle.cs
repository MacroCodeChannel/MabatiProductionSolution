namespace MabatiProductionSolution.Models
{
    public class Vehicle: UserCreationActivity
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string RegistrationNumber { get; set; }
        public string ChassisNumber { get; set; }
        public string EngineNumber { get; set; }
        public bool IsActive { get; set; }
        public string ModelType { get; set; }
        public int? VendorId { get; set; }
        public Vendor? Vendor { get; set; }

        public int StatusId { get; set; }
        public SystemCodeDetail Status { get; set; }

    }
}
