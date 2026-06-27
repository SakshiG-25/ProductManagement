using Application.Interfaces;
using Domain.Entities;

namespace Infrastructure.Data
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
        }

        private IRepository<Product>? _products;
        public IRepository<Product> Products =>
            _products ??= new Repositories.Repository<Product>(_context);

        private IRepository<Item>? _items;
        public IRepository<Item> Items =>
            _items ??= new Repositories.Repository<Item>(_context);

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}