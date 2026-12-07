namespace MabatiProductionSolution.Models
{
    public class Payment : UserCreationActivity
    {
        public int Id { get; set; }
        public string PaymentNumber { get; set; }
        public DateTime PaymentDate { get; set; }
        public int? OrderId { get; set; }
        public Order? Order { get; set; }
        public int CustomerId { get; set; }
        public Customer Customer { get; set; }
        public int SaleAgentId { get; set; }
        public SaleAgent SaleAgent { get; set; }
        public decimal AmountPaid { get; set; }
        public int PaymentModeId { get; set; }
        public SystemCodeDetail PaymentMode { get; set; }
        public string PaymentReference { get; set; }
        public bool IsActive { get; set; }
        public int StatusId { get; set; }
        public SystemCodeDetail Status { get; set; }
    }
}
