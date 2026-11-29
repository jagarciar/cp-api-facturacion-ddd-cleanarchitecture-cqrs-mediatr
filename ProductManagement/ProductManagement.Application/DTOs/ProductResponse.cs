using ProductManagement.Domain.ValueObjects;

namespace ProductManagement.Application.DTOs
{
    public class ProductResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public DateOnly ProductionDate { get; set; }
        public DateOnly ExpirationDate { get; set; }
        public ProductType Type { get; set; }
        public decimal Value { get; set; }
    }
}
