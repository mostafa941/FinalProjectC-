using System.ComponentModel.DataAnnotations;

namespace ITISystem.Models
{
    public class Department
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Department Name is required")]
        [StringLength(100)]
        [Display(Name = "Department Name")]
        public string Name { get; set; } = string.Empty;

        [StringLength(100)]
        [Display(Name = "Manager")]
        public string? Manager { get; set; }

        // Navigation Properties
        public virtual ICollection<Instructor> Instructors { get; set; } = new List<Instructor>();
        public virtual ICollection<Trainee> Trainees { get; set; } = new List<Trainee>();
        public virtual ICollection<Course> Courses { get; set; } = new List<Course>();
    }
}
