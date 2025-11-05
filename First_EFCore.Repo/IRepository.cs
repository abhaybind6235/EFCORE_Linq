using Microsoft.EntityFrameworkCore.Query;
using Microsoft.Web.Administration;
using System.Linq.Expressions;
using First_EFCore.Data.Models;

namespace First_EFCore.Repo
{
    public interface IRepository<TEntity> where TEntity : class
    {

        TEntity FindById(object id);

        void Insert(TEntity entity);

        void InsertList(List<TEntity> entity);

        void InsertCollection(List<TEntity> entityCollection);

        void DeleteCollection(List<TEntity> entityCollection);
        void Update(TEntity entity);

        void Delete(TEntity entity);

        Task Delete(object id);

        Task InsertAsync(TEntity entity);

        Task<List<TEntity>> GetAllAsync();

        Task<TEntity> GetAsync(int id);

        Task UpdateAsync(TEntity entity);

        RepositoryQuery<TEntity> Query();

        void ChangeEntityCollectionState<T>(ICollection<T> entityCollection, ObjectState state) where T : class;

        void ChangeEntityState(TEntity entity, ObjectState state);

        void UpdateWithoutAttach(TEntity entity);

        IEnumerable<TEntity> Get<TResult>(Expression<Func<TEntity, bool>> filter = null,
                                              Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy = null,
                                             Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>> include = null,
                                              bool trackingEnabled = false) where TResult : class;

        First_EFCoreDbContext GetContext();

        string GetOpenConnection();

        void SaveChanges();

        void Delete(List<TEntity> entity);
        void Dispose();
    }
}
