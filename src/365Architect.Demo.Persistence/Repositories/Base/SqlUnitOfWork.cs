using System.Data;
using _365Architect.Demo.Domain.Abstractions.Repositories.Sql.Base;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace _365Architect.Demo.Persistence.Repositories.Base
{
    /// <summary>
    /// Unit of work pattern to handle transaction
    /// </summary>
    public class SqlUnitOfWork : ISqlUnitOfWork, IDisposable
    {
        private readonly ApplicationDbContext context;
        private IDbContextTransaction? transaction;

        public SqlUnitOfWork(ApplicationDbContext context)
        {
            this.context = context;
        }

        /// <summary>
        /// Apply all changes in context to database
        /// </summary>
        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                return await context.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                // throw a more descriptive exception including inner message
                var inner = ex.InnerException?.Message ?? ex.Message;
                throw new Exception($"DbUpdateException: {inner}", ex);
            }
        }

        /// <summary>
        /// Begin a transaction
        /// </summary>
        public async Task<IDbTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default)
        {
            transaction = await context.Database.BeginTransactionAsync(cancellationToken);
            return transaction.GetDbTransaction();
        }

        /// <summary>
        /// Dispose current transaction
        /// </summary>
        public void Dispose()
        {
            try
            {
                transaction?.Dispose();
            }
            catch { }
        }
    }
}
