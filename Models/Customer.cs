using System.ComponentModel.DataAnnotations;

namespace ClassicModelsAPI.Models
{
    public class Customer
    {
        [Key]
        public int CustomerNumber { get; set; }
        public string? CustomerName { get; set; }
        public string? Phone { get; set; }
        public string? AddressLine1 { get; set; }
        public string? AddressLine2 { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? PostalCode { get; set; }
        public string? Country { get; set; }
        public int? SalesRepEmployeeNumber { get; set; }
        public decimal? CreditLimit { get; set; }
    }
}