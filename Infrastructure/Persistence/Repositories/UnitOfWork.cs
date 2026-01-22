using Domain.Entities;
using Microsoft.EntityFrameworkCore.Storage;

namespace Infrastructure.Persistence.Repositories;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;
    private IDbContextTransaction? _transaction;
    
    
    #region Repositories
    
    private IRepository<User> _users;
    public IRepository<User> Users => _users ??= new Repository<User>(_context);

    #endregion
    
    public UnitOfWork(AppDbContext context)
    {
        _context = context;
    }

    #region Transaction Management

    public Task<int> SaveChangesAsync(CancellationToken ct = default)
        => _context.SaveChangesAsync(ct);

    public async Task BeginTransactionAsync(CancellationToken ct = default)
    {
        // Zaten transaction varsa tekrar açma (nested senaryoları engeller)
        if (_transaction is not null) return;

        _transaction = await _context.Database.BeginTransactionAsync(ct);
    }

    public async Task CommitTransactionAsync(CancellationToken ct = default)
    {
        if (_transaction is null)
            return; // ya da throw new InvalidOperationException("No active transaction.");

        try
        {
            // Transaction commitinden önce, tüm değişiklikleri DB'ye yaz
            await _context.SaveChangesAsync(ct);

            await _transaction.CommitAsync(ct);
        }
        catch
        {
            await RollbackTransactionAsync(ct);
            throw;
        }
        finally
        {
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public async Task RollbackTransactionAsync(CancellationToken ct = default)
    {
        if (_transaction is null) return;

        try
        {
            await _transaction.RollbackAsync(ct);
        }
        finally
        {
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    #endregion

    #region Dispose


    public void Dispose()
    {
        _transaction?.Dispose();
        _context.Dispose();
    }

    #endregion
}