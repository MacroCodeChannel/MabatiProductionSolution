using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using MabatiProductionSolution.Models;

namespace MabatiProductionSolution.Areas.Admin.ViewModels;

public class CustomerReadViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string EmailAddress { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string PINNumber { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public List<OrderItemReadViewModel> LineItems { get; set; } = [];
    public decimal OrderTotal => LineItems.Sum(x => x.TotalPrice);
    public DateTime CreatedOn { get; set; }
    public ApplicationUser? CreatedBy { get; set; }
    public DateTime? ModifiedOn { get; set; }
    public ApplicationUser? ModifiedBy { get; set; }
}

public class CustomerFormViewModel
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string EmailAddress { get; set; } = string.Empty;

    [Required, StringLength(200)]
    public string Address { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string PINNumber { get; set; } = string.Empty;
}

public class ItemReadViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int ItemTypeId { get; set; }
    public string ItemTypeDescription { get; set; } = string.Empty;
    public SystemCodeDetail? ItemType { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public int StatusId { get; set; }
    public string StatusDescription { get; set; } = string.Empty;
    public SystemCodeDetail? Status { get; set; }
    public decimal Discount { get; set; }
    public decimal TotalPrice { get; set; }
    public string KeyFeatures { get; set; } = string.Empty;
    public string PhotoPath { get; set; } = string.Empty;
    public DateTime CreatedOn { get; set; }
    public ApplicationUser? CreatedBy { get; set; }
    public DateTime? ModifiedOn { get; set; }
    public ApplicationUser? ModifiedBy { get; set; }
}

public class ItemFormViewModel
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(200)]
    public string Description { get; set; } = string.Empty;

    [Display(Name = "Item Type")]
    public int ItemTypeId { get; set; }

    public int Quantity { get; set; }

    [Display(Name = "Unit Price")]
    public decimal UnitPrice { get; set; }

    [Display(Name = "Status")]
    public int StatusId { get; set; }

    public decimal Discount { get; set; }

    [Display(Name = "Key Features")]
    public string KeyFeatures { get; set; } = string.Empty;

    [Display(Name = "Photo Path")]
    public string PhotoPath { get; set; } = string.Empty;

    [Display(Name = "Photo")]
    public IFormFile? PhotoFile { get; set; }
}

public class OrderReadViewModel
{
    public int Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public DateTime OrderDate { get; set; }
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public Customer? Customer { get; set; }
    public int SaleAgentId { get; set; }
    public string SaleAgentName { get; set; } = string.Empty;
    public SaleAgent? SaleAgent { get; set; }
    public bool IsActive { get; set; }
    public List<OrderItemReadViewModel> LineItems { get; set; } = [];
    public decimal OrderTotal => LineItems.Sum(x => x.TotalPrice);
    public DateTime CreatedOn { get; set; }
    public ApplicationUser? CreatedBy { get; set; }
    public DateTime? ModifiedOn { get; set; }
    public ApplicationUser? ModifiedBy { get; set; }
}

public class OrderFormViewModel
{
    public int Id { get; set; }

    [Required, StringLength(50)]
    [Display(Name = "Order Number")]
    public string OrderNumber { get; set; } = string.Empty;

    [Display(Name = "Order Date")]
    public DateTime OrderDate { get; set; }

    [Display(Name = "Customer")]
    public int CustomerId { get; set; }

    [Display(Name = "Sale Agent")]
    public int SaleAgentId { get; set; }

    public string Address { get; set; } = string.Empty;

    public string Destination { get; set; } = string.Empty;

    public List<OrderLineEntryViewModel> LineItems { get; set; } = new List<OrderLineEntryViewModel> { new OrderLineEntryViewModel() };
}

public class OrderLineEntryViewModel
{
    [Display(Name = "Item")]
    public int ItemId { get; set; }

    [Range(1, int.MaxValue)]
    public int Quantity { get; set; } = 1;

    [Display(Name = "Unit Price")]
    public decimal UnitPrice { get; set; }

    public decimal Discount { get; set; }

    public decimal TotalPrice => Quantity * UnitPrice - Discount;
}

public class OrderItemReadViewModel
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public Order? Order { get; set; }
    public int ItemId { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public Item? Item { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Discount { get; set; }
    public decimal TotalPrice { get; set; }
}

public class OrderItemFormViewModel
{
    public int Id { get; set; }

    [Display(Name = "Order")]
    public int OrderId { get; set; }

    [Display(Name = "Item")]
    public int ItemId { get; set; }

    public int Quantity { get; set; }

    [Display(Name = "Unit Price")]
    public decimal UnitPrice { get; set; }

    public decimal Discount { get; set; }
}

public class SaleAgentReadViewModel
{
    public int Id { get; set; }
    public string AgentCode { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string EmailAddress { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string PINNumber { get; set; } = string.Empty;
    public string NationalIdNumber { get; set; } = string.Empty;
    public int GenderId { get; set; }
    public string GenderDescription { get; set; } = string.Empty;
    public SystemCodeDetail? Gender { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedOn { get; set; }
    public ApplicationUser? CreatedBy { get; set; }
    public DateTime? ModifiedOn { get; set; }
    public ApplicationUser? ModifiedBy { get; set; }
}

public class SaleAgentFormViewModel
{
    public int Id { get; set; }

    [Required, StringLength(50), Display(Name = "Agent Code")]
    public string AgentCode { get; set; } = string.Empty;

    [Required, StringLength(50), Display(Name = "First Name")]
    public string FirstName { get; set; } = string.Empty;

    [Required, StringLength(50), Display(Name = "Last Name")]
    public string LastName { get; set; } = string.Empty;

    [Required, StringLength(50), Display(Name = "Phone Number")]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required, StringLength(100), Display(Name = "Email Address")]
    public string EmailAddress { get; set; } = string.Empty;

    [Required, StringLength(200)]
    public string Address { get; set; } = string.Empty;

    [Required, StringLength(50), Display(Name = "PIN Number")]
    public string PINNumber { get; set; } = string.Empty;

    [Required, StringLength(50), Display(Name = "National ID Number")]
    public string NationalIdNumber { get; set; } = string.Empty;

    [Display(Name = "Gender")]
    public int GenderId { get; set; }
}

public class SystemCodeReadViewModel
{
    public int Id { get; set; }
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

public class SystemCodeFormViewModel
{
    public int Id { get; set; }

    [Required, StringLength(50)]
    public string Code { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Description { get; set; } = string.Empty;
}

public class VehicleReadViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string RegistrationNumber { get; set; } = string.Empty;
    public string ChassisNumber { get; set; } = string.Empty;
    public string EngineNumber { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public string ModelType { get; set; } = string.Empty;
    public int? VendorId { get; set; }
    public string VendorName { get; set; } = string.Empty;
    public Vendor? Vendor { get; set; }
    public DateTime CreatedOn { get; set; }
    public ApplicationUser? CreatedBy { get; set; }
    public DateTime? ModifiedOn { get; set; }
    public ApplicationUser? ModifiedBy { get; set; }
}

public class VehicleFormViewModel
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(50)]
    [Display(Name = "Registration Number")]
    public string RegistrationNumber { get; set; } = string.Empty;

    [Required, StringLength(50)]
    [Display(Name = "Chassis Number")]
    public string ChassisNumber { get; set; } = string.Empty;

    [Required, StringLength(50)]
    [Display(Name = "Engine Number")]
    public string EngineNumber { get; set; } = string.Empty;

    [Required, StringLength(50)]
    [Display(Name = "Model Type")]
    public string ModelType { get; set; } = string.Empty;

    [Display(Name = "Vendor")]
    public int? VendorId { get; set; }
}
