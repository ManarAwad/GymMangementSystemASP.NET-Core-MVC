using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GymManagement.DAL.Data.DbContexts;
using GymManagement.DAL.Data.Models;
using GymManagement.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace GymManagement.DAL.Repositories.Classes
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly GymDbContext dbContext;
        private readonly Dictionary<string, object> _repositories = []; // or initialize in constractor

        public UnitOfWork(GymDbContext dbContext , ISessionRepository sessionRepository)
        {
            this.dbContext = dbContext;
            SessionRepository = sessionRepository;
        }

        public ISessionRepository SessionRepository { get; }

        public IGenericRepository<TEntity> GetRepository<TEntity>() where TEntity : BaseEntity, new()
        {
            // check TEntity == ???  // plan , trainer , member
            var typeName = typeof(TEntity).Name;

            //if Entity exists => return
            if (_repositories.TryGetValue(typeName, out object? value))
                return (IGenericRepository<TEntity>)value;

            //in not => create , store , return
            else
            {
                var repo = new GenericRepository<TEntity>(dbContext);
                _repositories[typeName] = repo;
                return repo;
            }
        }

        public async Task<int> SeveChangesAsync(CancellationToken ct = default)
            => await dbContext.SaveChangesAsync(ct);
    }
}
