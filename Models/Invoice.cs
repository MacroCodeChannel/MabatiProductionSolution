namespace MabatiProductionSolution.Models
{
    public class Invoice: UserCreationActivity
    {
        public int Id { get; set; }
        public string InvoiceNumber { get; set; }
        public DateTime InvoiceDate { get; set; }
        public int OrderId { get; set; }
        public Order Order { get; set; }
        public int CustomerId { get; set; }
        public Customer Customer { get; set; }
        public int SaleAgentId { get; set; }
        public SaleAgent SaleAgent { get; set; }
        public bool IsActive { get; set; }

        public int StatusId { get; set; }
        public SystemCodeDetail Status { get; set; }
    }
    public class InvoiceLineItem
    {
        public int Id { get; set; }
        public int InvoiceId { get; set; }
        public Invoice Invoice { get; set; }
        public int ItemId { get; set; }
        public Item Item { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Discount { get; set; }
        public decimal TotalPrice => Quantity * UnitPrice - Discount;
    }
}
