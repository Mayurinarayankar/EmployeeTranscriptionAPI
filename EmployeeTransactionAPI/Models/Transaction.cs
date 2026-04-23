using System.Text.Json.Serialization;

namespace EmployeeTransactionAPI.Models
{
    public class Transaction
    {
        public Guid Id { get; set; }

        public Guid UserId { get; set; }

        public decimal Amount { get; set; }

        public string Type { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        [JsonIgnore]
        public Employee? Employee { get; set; }
    }
}