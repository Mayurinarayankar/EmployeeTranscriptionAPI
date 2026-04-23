using System.Text.Json.Serialization;

namespace EmployeeTransactionAPI.Models
{
    public class Employee
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string? Department { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        [JsonIgnore]
        public ICollection<Transaction> Transactions { get; set; }
            = new List<Transaction>();
    }
}