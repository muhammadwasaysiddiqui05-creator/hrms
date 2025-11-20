using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hrms.Models.UserModels
{
    public class CareerApplication
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Full Name")]
        public string FullName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [Display(Name = "Phone Number")]
        public string Phone { get; set; }

        [Required]
        [Display(Name = "Position Applied For")]
        public string Position { get; set; }

        [Required]
        [NotMapped]
        [Display(Name = "Resume / CV")]
        public IFormFile ResumeFile { get; set; }
        [Display(Name = "Resume Path")]
        public string ResumePath { get; set; }

        public DateTime DateApplied { get; set; } = DateTime.Now;
    }
}
