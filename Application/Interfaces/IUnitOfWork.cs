using Domain.Entities;

namespace Application.Interfaces
{
    public interface IUnitOfWork
    {
        IRepository<Product> Products { get; }

        IRepository<Item> Items { get; }

        Task<int> SaveChangesAsync();
    }
}