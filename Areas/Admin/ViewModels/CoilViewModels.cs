using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using MabatiProductionSolution.Models;

namespace MabatiProductionSolution.Areas.Admin.ViewModels;

public class CoilIndexViewModel
{
    public string? SearchTerm { get; set; }
    public int? VendorId { get; set; }
    public bool? IsActive { get; set; }
    public string SortBy { get; set; } = "createdOn";
    public string SortDir { get; set; } = "desc";
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public int TotalCount { get; set; }
    public List<CoilListItemViewModel> Items { get; set; } = [];
    public List<SelectListItem> VendorOptions { get; set; } = [];

    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
}

public class CoilListItemViewModel
{
    public int Id { get; set; }
    public string CoilNumber { get; set; } = string.Empty;
    public string CoilMaterial { get; set; } = string.Empty;
    public string Thickness { get; set; } = string.Empty;
    public string BatchNumber { get; set; } = string.Empty;
    public decimal ReceivedWeightKg { get; set; }
    public decimal TotalCost { get; set; }
    public DateOnly? ExpiryDate { get; set; }
    public int VendorId { get; set; }
    public string VendorName { get; set; } = string.Empty;
    public Vendor? Vendor { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedOn { get; set; }
    public string? CreatedById { get; set; }
    public ApplicationUser? CreatedBy { get; set; }
    public DateTime? ModifiedOn { get; set; }
    public string? ModifiedById { get; set; }
    public ApplicationUser? ModifiedBy { get; set; }
}

public class CoilFormViewModel
{
    public int Id { get; set; }

    [Required, StringLength(50), Display(Name = "Coil Number")]
    public string CoilNumber { get; set; } = string.Empty;

    [Required, StringLength(50), Display(Name = "Coil Material")]
    public string CoilMaterial { get; set; } = string.Empty;

    [Range(typeof(decimal), "0.001", "100"), Display(Name = "Thickness (mm)")]
    public string Thickness { get; set; } = string.Empty;

    [Required, StringLength(50), Display(Name = "Batch Number")]
    public string BatchNumber { get; set; } = string.Empty;

    [Range(typeof(decimal), "0.001", "999999999999999"), Display(Name = "Received weight (kg)")]
    public decimal ReceivedWeightKg { get; set; }

    [Range(typeof(decimal), "0", "999999999999999"), Display(Name = "Total Cost (KES)")]
    public decimal TotalCost { get; set; }

    [DataType(DataType.Date), Display(Name = "Expiry date")]
    public DateOnly? ExpiryDate { get; set; }

    [Display(Name = "Vendor")]
    public int VendorId { get; set; }

    public List<SelectListItem> VendorOptions { get; set; } = [];
}

public class CoilDetailsViewModel
{
    public int Id { get; set; }
    public string CoilNumber { get; set; } = string.Empty;
    public string CoilMaterial { get; set; } = string.Empty;
    public string Thickness { get; set; } = string.Empty;
    public string BatchNumber { get; set; } = string.Empty;
    public decimal ReceivedWeightKg { get; set; }
    public decimal TotalCost { get; set; }
    public DateOnly? ExpiryDate { get; set; }
    public int VendorId { get; set; }
    public string VendorName { get; set; } = string.Empty;
    public Vendor? Vendor { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedOn { get; set; }
    public string? CreatedById { get; set; }
    public ApplicationUser? CreatedBy { get; set; }
    public DateTime? ModifiedOn { get; set; }
    public string? ModifiedById { get; set; }
    public ApplicationUser? ModifiedBy { get; set; }
}