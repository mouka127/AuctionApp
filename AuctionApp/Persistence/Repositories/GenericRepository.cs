using AuctionApp.Persistence.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AuctionApp.Persistence.Repositories;

public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
{
    protected readonly AuctionDbContext _auctionDbContext;
    private DbSet<T> _dbSet => _auctionDbContext.Set<T>();

    protected GenericRepository(AuctionDbContext context)
    {
        _auctionDbContext = context;
    }

    public void Add(T entity)
    {
        _dbSet.Add(entity);
        _auctionDbContext.SaveChanges();
    }

    public void Update(T entity)
    {
        _auctionDbContext.Update(entity);
        _auctionDbContext.SaveChanges();
    }

    public List<T> GetAll()
    {
        return _dbSet.ToList();
    }

    public void Delete(T entity)
    {
        _dbSet.Remove(entity);
        _auctionDbContext.SaveChanges();
    }
    
    public T GetById(int id)
    {
        var entity = _auctionDbContext.Find<T>(id);
        return entity;
    }
}