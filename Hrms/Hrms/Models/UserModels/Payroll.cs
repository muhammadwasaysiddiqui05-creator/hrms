using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hrms.Models.UserModels
{
    public class Payroll
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int EmployeeId { get; set; }

        [ForeignKey("EmployeeId")]
        public User Employee { get; set; }

        [Required]
        public decimal BasicSalary { get; set; }

        public decimal Allowances { get; set; }
        public decimal Deductions { get; set; }

        public DateTime Month { get; set; }
    }
}
