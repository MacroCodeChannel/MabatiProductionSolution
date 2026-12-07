using System.ComponentModel.DataAnnotations;

namespace MabatiProductionSolution.Areas.Admin.ViewModels;

public class RoleIndexViewModel
{
    public List<RoleListItemViewModel> Items { get; set; } = [];
}

public class RoleListItemViewModel
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string NormalizedName { get; set; } = string.Empty;
    public int UserCount { get; set; }
}

public class RoleFormViewModel
{
    public string? Id { get; set; }

    [Required, StringLength(256), Display(Name = "Role Name")]
    public string Name { get; set; } = string.Empty;
}

public class RoleDetailsViewModel
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string NormalizedName { get; set; } = string.Empty;
    public List<string> Users { get; set; } = [];
}

public class RoleDeleteViewModel
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int UserCount { get; set; }
    public List<string> Users { get; set; } = [];
}
