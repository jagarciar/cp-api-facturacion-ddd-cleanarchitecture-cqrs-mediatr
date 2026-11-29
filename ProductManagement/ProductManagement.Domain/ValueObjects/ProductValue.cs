using ProductManagement.Domain.Exceptions;

namespace ProductManagement.Domain.ValueObjects
{
    public record ProductValue
    {
        public decimal Value { get; }

        public ProductValue(decimal value)
        {
            if (value < 0)
            {
                throw new ExceptionDomain("Product value must be greater or equals than zero.");
            }
            Value = value;
        }   
    }
}
