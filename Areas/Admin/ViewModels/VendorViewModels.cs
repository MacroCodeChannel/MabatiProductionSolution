using System.ComponentModel.DataAnnotations;
using MabatiProductionSolution.Models;

namespace MabatiProductionSolution.Areas.Admin.ViewModels;

public class VendorIndexViewModel
{
    public string? SearchTerm { get; set; }
    public bool? IsActive { get; set; }
    public string SortBy { get; set; } = "name";
    public string SortDir { get; set; } = "asc";
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public int TotalCount { get; set; }
    public List<VendorListItemViewModel> Items { get; set; } = [];

    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
}

public class VendorListItemViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string EmailAddress { get; set; } = string.Empty;
    public string PhysicalAddress { get; set; } = string.Empty;
    public string PINNumber { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime CreatedOn { get; set; }
    public string? CreatedById { get; set; }
    public ApplicationUser? CreatedBy { get; set; }
    public DateTime? ModifiedOn { get; set; }
    public string? ModifiedById { get; set; }
    public ApplicationUser? ModifiedBy { get; set; }
}

public class VendorFormViewModel
{
    public int Id { get; set; }

    [Required, StringLength(50), Display(Name = "Vendor Name")]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(13), Display(Name = "Phone Number")]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required, StringLength(50), Display(Name = "Email Address")]
    public string EmailAddress { get; set; } = string.Empty;

    [Required, StringLength(100), Display(Name = "Physical Address")]
    public string PhysicalAddress { get; set; } = string.Empty;

    [Required, StringLength(50), Display(Name = "PIN Number")]
    public string PINNumber { get; set; } = string.Empty;

}

public class VendorDetailsViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string EmailAddress { get; set; } = string.Empty;
    public string PhysicalAddress { get; set; } = string.Empty;
    public string PINNumber { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime CreatedOn { get; set; }
    public string? CreatedById { get; set; }
    public ApplicationUser? CreatedBy { get; set; }
    public DateTime? ModifiedOn { get; set; }
    public string? ModifiedById { get; set; }
    public ApplicationUser? ModifiedBy { get; set; }
}