using System.Linq.Expressions;

namespace Infrastructure.Persistence.Repositories;

    /// <summary>
    /// Generic repository interface
    /// CRUD operasyonları ve query işlemleri
    /// </summary>
    /// <typeparam name="TEntity">Entity tipi</typeparam>
    public interface IRepository<TEntity> where TEntity : class
    {
        /// <summary>
        /// ID ile entity getir
        /// </summary>
        Task<TEntity?> GetByIdAsync(Guid id);

        /// <summary>
        /// Tüm entity'leri getir
        /// </summary>
        Task<IEnumerable<TEntity>> GetAllAsync();

        /// <summary>
        /// Condition'a göre entity'leri getir
        /// </summary>
        Task<IEnumerable<TEntity>> FindAsync(Expression<Func<TEntity, bool>> predicate);

        /// <summary>
        /// Condition'a göre tek entity getir
        /// </summary>
        Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate);

        /// <summary>
        /// Queryable - complex query'ler için
        /// </summary>
        IQueryable<TEntity> Query();

        /// <summary>
        /// Entity ekle
        /// </summary>
        Task<TEntity> AddAsync(TEntity entity);

        /// <summary>
        /// Birden fazla entity ekle
        /// </summary>
        Task AddRangeAsync(IEnumerable<TEntity> entities);

        /// <summary>
        /// Entity güncelle
        /// </summary>
        void Update(TEntity entity);

        /// <summary>
        /// Birden fazla entity güncelle
        /// </summary>
        void UpdateRange(IEnumerable<TEntity> entities);

        /// <summary>
        /// Entity sil
        /// </summary>
        void Remove(TEntity entity);

        /// <summary>
        /// Birden fazla entity sil
        /// </summary>
        void RemoveRange(IEnumerable<TEntity> entities);

        /// <summary>
        /// Entity var mı?
        /// </summary>
        Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate);

        /// <summary>
        /// Count
        /// </summary>
        Task<int> CountAsync(Expression<Func<TEntity, bool>>? predicate = null);
    }