using System.ComponentModel.DataAnnotations;

namespace MabatiProductionSolution.Models
{
    public class Vendor : UserCreationActivity
    {
        public int Id { get; set; }

        [Required, StringLength(50), Display(Name = "Vendor Name")]
        public string Name { get; set; }

        [Required, StringLength(13), Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; }


        [Required, StringLength(50), Display(Name = "Email Address")]
        public string EmailAddress{ get; set; }

        [Required, StringLength(100), Display(Name = "Physical Address")]
        public string? PhysicalAddress { get; set; }

        [Required, StringLength(50), Display(Name = "PIN Number")]
        public string? PINNumber { get; set; }

        public bool IsActive { get; set; } = true;
        public int StatusId { get; set; }
        public SystemCodeDetail Status { get; set; }
    }
}
