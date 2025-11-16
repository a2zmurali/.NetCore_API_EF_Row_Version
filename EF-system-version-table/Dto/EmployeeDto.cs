namespace EF_system_version_table.Dto
{
    // DTOs/EmployeeDto.cs
    public class EmployeeDto
    {
        public int? EmployeeId { get; set; }
        public string Name { get; set; }
        public string Position { get; set; }
        public decimal Salary { get; set; }
        public string Street { get; set; }
        public string City { get; set; }
        public string Pincode { get; set; }
        public string? RowVersion { get; set; } // base64 string returned AFTER creation
    }

}
