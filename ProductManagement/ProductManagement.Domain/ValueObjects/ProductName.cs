using ProductManagement.Domain.Exceptions;

namespace ProductManagement.Domain.ValueObjects
{
    public record ProductName
    {
        public string Value { get; }

        public ProductName(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ExceptionDomain("Product name cannot be null or empty.");
            }
            if (value.Any(char.IsWhiteSpace))
            {
                throw new ExceptionDomain("Product name cannot contain whitespace.");
            }
            Value = value;
        }
    }
}
