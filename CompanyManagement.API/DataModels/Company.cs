using System.ComponentModel.DataAnnotations;

namespace CompanyManagement.API.DataModels
{
    public class Company
    {
        [Key]
        public Guid Id { get; set; }
        public string CompanyName { get; set; } = "";
        public string IsActive { get; set; } = "";
        public Guid TenantId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime ModifiedAt { get; set; }
        public Guid CreatedBy { get; set; }
        public Guid ModifiedBy { get; set; }
    }
}
