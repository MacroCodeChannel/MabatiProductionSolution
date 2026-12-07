using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Identity;
using MabatiProductionSolution.Models;

namespace MabatiProductionSolution.Areas.Admin.ViewModels;

public class UserIndexViewModel
{
    public List<UserListItemViewModel> Items { get; set; } = [];
}

public class UserListItemViewModel
{
    public string Id { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? GenderDescription { get; set; }
    public string? UserTypeDescription { get; set; }
    public string? SalesAgentName { get; set; }
    public bool EmailConfirmed { get; set; }
    public bool IsLockedOut { get; set; }
    public DateTimeOffset? LockoutEnd { get; set; }
    public List<string> Roles { get; set; } = [];
}

public class UserFormViewModel
{
    public string? Id { get; set; }

    [Required, EmailAddress, Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Required, Display(Name = "First Name")]
    public string FirstName { get; set; } = string.Empty;

    [Display(Name = "Middle Name")]
    public string? MiddleName { get; set; }

    [Required, Display(Name = "Last Name")]
    public string LastName { get; set; } = string.Empty;

    [Display(Name = "Gender")]
    public int? GenderId { get; set; }

    [Display(Name = "User Type")]
    public int? UserTypeId { get; set; }

    [Display(Name = "Sales Agent")]
    public int? SalesAgentId { get; set; }

    [Display(Name = "Roles")]
    public List<string> SelectedRoles { get; set; } = [];

    [Display(Name = "Set Initial Password")]
    public string? Password { get; set; }

    public List<SelectListItem> GenderOptions { get; set; } = [];
    public List<SelectListItem> UserTypeOptions { get; set; } = [];
    public List<SelectListItem> SalesAgentOptions { get; set; } = [];
    public List<SelectListItem> RoleOptions { get; set; } = [];
}

public class UserDetailsViewModel
{
    public string Id { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string? MiddleName { get; set; }
    public string LastName { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? GenderDescription { get; set; }
    public string? UserTypeDescription { get; set; }
    public string? SalesAgentName { get; set; }
    public bool EmailConfirmed { get; set; }
    public bool LockoutEnabled { get; set; }
    public bool IsLockedOut { get; set; }
    public DateTimeOffset? LockoutEnd { get; set; }
    public List<string> Roles { get; set; } = [];
}

public class UserPasswordAdminViewModel
{
    [Required]
    public string Id { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    [Required, DataType(DataType.Password), MinLength(6), Display(Name = "New Password")]
    public string NewPassword { get; set; } = string.Empty;

    [Required, DataType(DataType.Password), Compare(nameof(NewPassword)), Display(Name = "Confirm Password")]
    public string ConfirmPassword { get; set; } = string.Empty;
}

public class UserDeleteViewModel
{
    public string Id { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public bool IsLockedOut { get; set; }
}
