using EF_system_version_table.Models;
using EmployeeVersionedEFCore.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeVersionedEFCore.Models
{
    public class Test 
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }
        public string Name { get; set; }
      
       
    }
}
