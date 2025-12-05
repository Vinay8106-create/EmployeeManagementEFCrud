using Galaxy.Domain.Models;


namespace EmployeeManagement.Domain.Model
{
    public class Employee : BaseEntity
    {
        public long Id { get; set; }
        public string? FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string? LastName { get; set; }
        public string? ContactNo { get; set; }
        public string? Email { get; set; }
        public int StatusId { get; set; }
        public string? StatusValue { get; set; }
        
    }
}
