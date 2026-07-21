using Ecommerce_DBFirst.Interfaces;

namespace Ecommerce_DBFirst.Services
{
    public class OperationService : ITransientOperation, IScopedOperation, ISingletonOperation
    {
        public string OperationId { get; } = Guid.NewGuid().ToString("N")[..8];
    }
}
