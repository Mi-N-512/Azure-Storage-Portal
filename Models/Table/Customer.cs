using Azure.Data.Tables;
using Azure;
using System.ComponentModel.DataAnnotations;

namespace Project_CLDV6212_POE.Models.Table
{
    public class Customer : ITableEntity

    {
        public string PartitionKey { get; set; } = "Customer";
        public string RowKey { get; set; } = Guid.NewGuid().ToString();
        public DateTimeOffset? Timestamp { get; set; }
        public ETag ETag { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Email { get; set; }

        [Required]
        public string PhoneNumber { get; set; }
    }
}