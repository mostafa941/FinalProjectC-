using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ITISystem.Models
{
    public class Instructor
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Instructor Name is required")]
        [StringLength(100)]
        [Display(Name = "Instructor Name")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Image URL")]
        [StringLength(500)]
        public string? Imag { get; set; }

        [Required(ErrorMessage = "Salary is required")]
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Salary")]
        [Range(0, double.MaxValue, ErrorMessage = "Salary must be a positive number")]
        public decimal Salary { get; set; }

        [StringLength(200)]
        [Display(Name = "Address")]
        public string? Address { get; set; }

        // Foreign Keys
        [Required]
        [Display(Name = "Department")]
        public int Dept_Id { get; set; }

        [Required]
        [Display(Name = "Course")]
        public int Crs_Id { get; set; }

        // Navigation Properties
        [ForeignKey("Dept_Id")]
        public virtual Department? Department { get; set; }

        [ForeignKey("Crs_Id")]
        public virtual Course? Course { get; set; }
    }
}
