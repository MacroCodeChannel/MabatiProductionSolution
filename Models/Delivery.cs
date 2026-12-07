namespace MabatiProductionSolution.Models
{
    public class Delivery: UserCreationActivity
    {
        public int Id { get; set; }
        public string DeliveryNumber { get; set; }
        public DateTime DeliveryDate { get; set; }
        public int? OrderId { get; set; }
        public Order? Order { get; set; }
        public int CustomerId { get; set; }
        public Customer Customer { get; set; }
        public int SaleAgentId { get; set; }
        public SaleAgent SaleAgent { get; set; }
        public int VehicleId { get; set; }
        public Vehicle Vehicle { get; set; }
        public string DriverId { get; set; }
        public ApplicationUser Driver { get; set; }
        public string Destination { get; set; }
        public string Address { get; set; }
        public bool IsActive { get; set; }
        public string ReceiverFirstName { get; set; }
        public string ReceiverLastName { get; set; }
        public string ReceiverPhoneNumber { get; set; }
        public DateTime ReceivedDate { get; set; }

        public int StatusId { get; set; }
        public SystemCodeDetail Status { get; set; }
    }
}
