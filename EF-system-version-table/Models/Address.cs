using Microsoft.EntityFrameworkCore;

namespace EmployeeVersionedEFCore.Models
{
    [Owned]
    public class Address
    {
        public string Street { get; set; }
        public string City { get; set; }
        public string Pincode { get; set; }
    }
}
