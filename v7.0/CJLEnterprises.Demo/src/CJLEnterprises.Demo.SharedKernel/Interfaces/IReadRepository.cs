using Ardalis.Specification;

namespace CJLEnterprises.Demo.SharedKernel.Interfaces;

public interface IReadRepository<T> : IReadRepositoryBase<T> where T : class, IAggregateRoot
{
}
