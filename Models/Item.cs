namespace MabatiProductionSolution.Models
{
    public class Item:UserCreationActivity
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int ItemTypeId { get; set; }
        public SystemCodeDetail ItemType { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public int StatusId { get; set; }
        public SystemCodeDetail Status { get; set; }
        public decimal TotalPrice => Quantity * UnitPrice - Discount;
        public decimal Discount { get; set; }
        public string KeyFeatures { get; set; }
        public string PhotoPath { get; set; }
    }
}
