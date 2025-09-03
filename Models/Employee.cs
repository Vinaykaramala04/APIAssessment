using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace APITestToday.Models
{
    public class Employee
    {

        [Key]
        public int EmployeeId { get; set; }
        [Required]
        [MaxLength(100)]
        public string? Name { get; set; }

        [Required]
        [MaxLength(100)]
        public string? Email { get; set; }
        public string? Role { get; set; }
        public int? DepartmentId { get; set; }
        public Department? Department { get; set; }
        public ICollection<Department>? ManagedDepartments { get; set; } 
        public ICollection<Project>? Projects { get; set; }
    }
}






