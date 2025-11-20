using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hrms.Models.UserModels
{
    public class Attendence
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int EmployeeId { get; set; }

        [ForeignKey("EmployeeId")]
        public User Employee { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime? Date { get; set; }

        [Required]
        [DataType(DataType.Time)]
        public TimeSpan? CheckIn { get; set; }

        [Required]
        [DataType(DataType.Time)]
        public TimeSpan? CheckOut { get; set; }

        public string Status {get; set;}
    }

    }
