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
            Value = value.Trim().Replace(" ", "");
        }
    }
}
