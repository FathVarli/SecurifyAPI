using Domain.Entities;

namespace Infrastructure.Persistence.Repositories;

/// <summary>
/// Unit of Work pattern interface
/// Transaction yönetimi ve repository erişimi
/// </summary>
public interface IUnitOfWork : IDisposable
{

    #region Repositories

    IRepository<User> Users { get; }

    #endregion
    
    /// <summary>
    /// Değişiklikleri kaydet (commit)
    /// </summary>
    Task<int> SaveChangesAsync(CancellationToken ct = default);


    /// <summary>
    /// Transaction başlat
    /// </summary>
    Task BeginTransactionAsync(CancellationToken ct = default);

    /// <summary>
    /// Transaction commit
    /// </summary>
    Task CommitTransactionAsync(CancellationToken ct = default);

    /// <summary>
    /// Transaction rollback
    /// </summary>
    Task RollbackTransactionAsync(CancellationToken ct = default);
}