using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EF_system_version_table.Models
{
    public abstract class BaseEntity
    {
        [Timestamp]
        public byte[] RowVersion { get; set; }
       
    }
}
