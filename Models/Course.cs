using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ITISystem.Models
{
    public class Course
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Course Name is required")]
        [StringLength(100)]
        [Display(Name = "Course Name")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Full Degree")]
        public int Degree { get; set; }

        [Display(Name = "Minimum Degree")]
        public int MinDegree { get; set; }

        [Display(Name = "Hours")]
        public int Hrs { get; set; }

        // Foreign Key
        [Required]
        [Display(Name = "Department")]
        public int Dept_Id { get; set; }

        // Navigation Properties
        [ForeignKey("Dept_Id")]
        public virtual Department? Department { get; set; }

        public virtual ICollection<Instructor> Instructors { get; set; } = new List<Instructor>();
        public virtual ICollection<CrsResult> CrsResults { get; set; } = new List<CrsResult>();
    }
}
