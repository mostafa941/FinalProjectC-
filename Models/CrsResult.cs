using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ITISystem.Models
{
    public class CrsResult
    {
        [Key]
        public int Id { get; set; }

        [Display(Name = "Degree")]
        public int Degree { get; set; }

        // Foreign Keys
        [Required]
        [Display(Name = "Course")]
        public int Crs_Id { get; set; }

        [Required]
        [Display(Name = "Trainee")]
        public int Trainee_Id { get; set; }

        // Navigation Properties
        [ForeignKey("Crs_Id")]
        public virtual Course? Course { get; set; }

        [ForeignKey("Trainee_Id")]
        public virtual Trainee? Trainee { get; set; }
    }
}
