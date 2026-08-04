using ECommerce.Application.IRepository;
using ECommerce.Domain;
using ECommerce.Infrastructure.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Infrastructure.Repositories
{
    public class Repository<T> : IRepository<T> where T : BaseEntity
    {
        protected readonly ApplicationDbContext context;
        protected DbSet<T> dbSet { get; set; }

        public Repository(ApplicationDbContext context)
        {
            this.context = context;
            dbSet = context.Set<T>();
        }

        public void Remove(T entity)
             => dbSet.Remove(entity);

        public async Task<IReadOnlyList<T>> GetAllAsync()
             => await dbSet.AsNoTracking().ToListAsync();

        public async Task<T?> GetAsync(int id)
              => await dbSet.FindAsync(id);

        public async Task AddAsync(T entity)
             => await dbSet.AddAsync(entity);

        public void Update(T entity)
                => dbSet.Update(entity);
    }
}
