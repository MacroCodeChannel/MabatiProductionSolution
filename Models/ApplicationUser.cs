using Microsoft.AspNetCore.Identity;

namespace MabatiProductionSolution.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string? LastName { get; set; }
        public string? FullName => string.Join(" ", new[] { FirstName, MiddleName, LastName }.Where(s => !string.IsNullOrWhiteSpace(s)));
        public int? GenderId { get; set; }
        public SystemCodeDetail? Gender { get; set; }
        public int? UserTypeId { get; set; }
        public SystemCodeDetail? UserType { get; set; }
        public int? SalesAgentId { get; set; }
        public SaleAgent? SalesAgent { get; set; }
    }
}
