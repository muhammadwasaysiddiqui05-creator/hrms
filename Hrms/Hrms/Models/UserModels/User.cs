using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hrms.Models.UserModels
{
    public class User
    {
        [Key]
        public int Id { get; set; }

       
        [Display(Name = "Full Name")]
        public string FullName { get; set; }

       
        [EmailAddress]
        public string Email { get; set; }

       
        public string Password { get; set; }

       

        public string Phone { get; set; }
        // NEW FIELD ADDED ↓↓↓
        public string? Department { get; set; }
        public string Role { get; set; } // Admin / Employee
        public DateTime DateCreated { get; set; }
        // IMAGE PATH SAVED IN DATABASE
        public string ImageUrl { get; set; }

        // FILE USED ONLY FOR UPLOAD (NOT MAPPED)
        [NotMapped]
        public IFormFile? ImageFile { get; set; }
    }
}
