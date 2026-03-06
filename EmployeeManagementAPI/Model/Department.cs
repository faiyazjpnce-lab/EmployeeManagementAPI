using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.InteropServices;

namespace EmployeeManagementAPI.Model
{
    [Table("departmentTbl")]
    public class Department
    {
        [Key,DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int departmentId { get; set; }

        [Required, MaxLength(50)]
        public string departmentName { get; set; } = string.Empty;
        public bool isActive { get; set; }

    }
}
