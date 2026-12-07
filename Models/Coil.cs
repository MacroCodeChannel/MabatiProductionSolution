using System.ComponentModel.DataAnnotations;

namespace MabatiProductionSolution.Models
{
    public class Coil : UserCreationActivity
    {
        public int Id { get; set; }

        [Required, StringLength(50), Display(Name = "Coil Number")]
        public string CoilNumber { get; set; }

        [Required, StringLength(50), Display(Name = "Coil Material")]

        public string CoilMaterial { get; set; }


        [Range(typeof(decimal), "0.001", "100"), Display(Name = "Thickness (mm)")]
        public string Thickness{ get; set; }

        [Required, StringLength(50), Display(Name = "Batch Number")]

        public string BatchNumber { get; set; }


        [Range(typeof(decimal), "0.001", "999999999999999"), Display(Name = "Received weight (kg)")]

        public decimal ReceivedWeightKg{ get; set; }


        [Range(typeof(decimal), "0", "999999999999999"), Display(Name = "Total Cost (KES)")]

        public decimal TotalCost { get; set; }


        [DataType(DataType.Date), Display(Name = "Expiry date")]
        public DateOnly? ExpiryDate { get; set; }

        public int VendorId { get; set; }

        public Vendor Vendor { get; set; }

        public bool IsActive { get; set; } = true;

        public int StatusId { get; set; }
        public SystemCodeDetail Status { get; set; }
    }
}
