using System.ComponentModel.DataAnnotations;

namespace ComicSystem2.Models
{
    public class Department
    {
        [Key]
        public int DepartmentId { get; set; }

        [Required]
        public string DepartmentCode { get; set; }

        [Required]
        public string DepartmentName { get; set; }

        public string? Location { get; set; }

        public int NumberOfPersonals { get; set; }

        public ICollection<Employee>? Employees { get; set; }
    }
}
