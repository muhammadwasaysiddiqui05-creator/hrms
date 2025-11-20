using System.ComponentModel.DataAnnotations;

namespace Hrms.Models.UserModels
{
    public class Support
    {
            public int Id { get; set; }

            [Required]
            [StringLength(100)]
            public string Subject { get; set; }

            [Required]
            public string Message { get; set; }

            public DateTime CreatedAt { get; set; } = DateTime.Now;
        }
    }

