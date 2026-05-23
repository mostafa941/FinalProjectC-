using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ITISystem.Models
{
    public class Trainee
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Trainee Name is required")]
        [StringLength(100)]
        [Display(Name = "Trainee Name")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Image URL")]
        [StringLength(500)]
        public string? Imag { get; set; }

        [StringLength(200)]
        [Display(Name = "Address")]
        public string? Address { get; set; }

        [Display(Name = "Grade")]
        public int? Grade { get; set; }

        // Foreign Key
        [Required]
        [Display(Name = "Department")]
        public int Dept_Id { get; set; }

        // Navigation Properties
        [ForeignKey("Dept_Id")]
        public virtual Department? Department { get; set; }

        public virtual ICollection<CrsResult> CrsResults { get; set; } = new List<CrsResult>();
    }
}
