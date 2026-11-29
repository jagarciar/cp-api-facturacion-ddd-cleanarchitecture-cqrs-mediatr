using ProductManagement.Domain.Exceptions;
using ProductManagement.Domain.ValueObjects;

namespace ProductManagement.Domain.Entities
{
    public class Product : Base
    {
        public DateOnly ProductionDate { get; private set; }
        public DateOnly ExpirationDate { get; private set; }
        public ProductName Name { get; private set; }
        public ProductValue Value { get; private set; }
        public ProductType Type { get; private set; }

        private Product() { }

        public Product(DateOnly productionDate, DateOnly expirationDate, ProductName name, ProductValue value, ProductType type)
        {
            Validate(productionDate, expirationDate, name, value, type);
            ProductionDate = productionDate;
            ExpirationDate = expirationDate;
            Name = name;
            Value = value;
            Type = type;
        }

        public void Update(DateOnly productionDate, DateOnly expirationDate, ProductName name, ProductValue value, ProductType type)
        {
            Validate(productionDate, expirationDate, name, value, type);
            ProductionDate = productionDate;
            ExpirationDate = expirationDate;
            Name = name;
            Value = value;
            Type = type;
        }

        private void Validate(DateOnly productionDate, DateOnly expirationDate, ProductName name, ProductValue value, ProductType type)
        {
            if(name is null)
            {
                throw new ExceptionDomain("Product name cannot be null.");
            }
            if(value is null)
            {
                throw new ExceptionDomain("Product value cannot be null.");
            }
            if(!Enum.IsDefined(typeof(ProductType), type))
            {
                throw new ExceptionDomain("Invalid product type.");
            }
            if(productionDate >= expirationDate)
            {
                throw new ExceptionDomain("Production date cannot be greater than expiration date.");
            }
        }
    }
}
