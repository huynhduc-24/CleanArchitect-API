using System.Linq.Expressions;
using _365Architect.Demo.Contract.Enumerations;
using _365Architect.Demo.Contract.Exceptions;
using _365Architect.Demo.Domain.Abstractions.Repositories.Sql;
using _365Architect.Demo.Domain.Constants;
using _365Architect.Demo.Domain.Entities;
using _365Architect.Demo.Persistence.Repositories.Base;

namespace _365Architect.Demo.Persistence.Repositories
{
    /// <summary>
    /// Implementation of ICategoryRepository
    /// </summary>
    public class CategorySqlRepository : GenericSqlRepository<Category, int>, ICategorySqlRepository
    {
        /// <summary>
        /// Implementation of ICategoryRepository
        /// </summary>
        public CategorySqlRepository(ApplicationDbContext context) : base(context)
        {
        }

        /// <summary>
        /// Override base method, set CreatedAt to now
        /// </summary>
        /// <param name="entity"></param>
        public void Add(Category entity)
        {
            entity.CreatedAt = DateTime.UtcNow;
            base.Add(entity);
        }

        /// <summary>
        /// Override base method, set UpdateAt to now
        /// </summary>
        /// <param name="entity"></param>
        public void Update(Category entity)
        {
            entity.UpdatedAt = DateTime.UtcNow;
            base.Update(entity);
        }

        /// <summary>
        /// Override base method, throw not found exception when entity was not found
        /// </summary>
        /// <param name="id">ID of Domain entity</param>
        /// <param name="cancellationToken"></param>
        /// <param name="includeProperties">Include any relationship if needed</param>
        /// <returns>Domain entity with given id or null if entity with given id not found</returns>
        public async Task<Category?> FindByIdAsync(int id, bool isTracking = false, CancellationToken cancellationToken = default, params Expression<Func<Category, object>>[] includeProperties)
        {
            // Call base method
            Category? category = await base.FindByIdAsync(id, isTracking, cancellationToken, includeProperties);

            // Throw not found exception when category is null
            if (category is null)
                CustomException.ThrowNotFoundException(typeof(Category), MsgCode.ERR_SAMPLE_ID_NOT_FOUND, CategoryConst.MSG_SAMPLE_ID_NOT_FOUND);

            // Return founded category
            return category;
        }
    }
}