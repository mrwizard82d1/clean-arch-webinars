using Ardalis.Specification.EntityFrameworkCore;
using CJLEnterprises.Demo.SharedKernel.Interfaces;

namespace CJLEnterprises.Demo.Infrastructure.Data;

// inherit from Ardalis.Specification type
public class EfRepository<T> : RepositoryBase<T>, IReadRepository<T>, IRepository<T> where T : class, IAggregateRoot
{
  public EfRepository(AppDbContext dbContext) : base(dbContext)
  {
  }
}
