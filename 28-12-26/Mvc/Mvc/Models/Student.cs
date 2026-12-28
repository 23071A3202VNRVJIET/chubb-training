using System.ComponentModel.DataAnnotations;
namespace Mvc.Models
{
    public class Student
    {
        [Range(1, 9999, ErrorMessage = "Enter a valid student ID")]
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [StringLength(50, MinimumLength = 3,
            ErrorMessage = "Name must contain 3 to 50 characters")]
        public string Name { get; set; } = "";

        [Required(ErrorMessage = "Course is required")]
        public string Course { get; set; } = "";

        [Range(0, 100, ErrorMessage = "Marks must be between 0 and 100")]
        public int Marks { get; set; }
    }
}