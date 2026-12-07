using System.ComponentModel.DataAnnotations;
using MabatiProductionSolution.Models;

namespace MabatiProductionSolution.Areas.Admin.ViewModels;

public class SystemCodeDetailFormViewModel
{
    public int Id { get; set; }

    [Required, Display(Name = "System Code")]
    public int SystemCodeId { get; set; }

    [Required, StringLength(50)]
    public string Code { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Description { get; set; } = string.Empty;
}

public class SystemCodeDetailReadViewModel
{
    public int Id { get; set; }
    public int SystemCodeId { get; set; }
    public string SystemCodeDescription { get; set; } = string.Empty;
    public SystemCode? SystemCode { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime CreatedOn { get; set; }
    public string? CreatedById { get; set; }
    public ApplicationUser? CreatedBy { get; set; }
    public DateTime? ModifiedOn { get; set; }
    public string? ModifiedById { get; set; }
    public ApplicationUser? ModifiedBy { get; set; }
}
