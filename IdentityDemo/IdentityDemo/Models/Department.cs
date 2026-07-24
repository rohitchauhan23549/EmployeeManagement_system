using Microsoft.AspNetCore.Authorization;
using System.ComponentModel.DataAnnotations;

namespace IdentityDemo.Models
{
   
    public class Department
    {
        [Key]
        public int DepartmentId { get; set; }

        [Required(ErrorMessage = "Department Name is required")]
        [StringLength(50)]
        public string DepartmentName { get; set; }

        [StringLength(200)]
        public string? Description { get; set; }

        // Navigation Property
        public List<Employee> Employees { get; set; } = new List<Employee>();
    }
}
