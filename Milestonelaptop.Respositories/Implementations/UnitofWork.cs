using Milestonelaptop.Repositories.Data;
using Milestonelaptop.Repositories.Interfaces;

namespace Milestonelaptop.Repositories.Implementations
{   
        public class UnitOfWork : IUnitOfWork
        {
            private readonly MilestoneDbContext _context;

            public UnitOfWork(MilestoneDbContext context)
            {
                _context = context;
            }

            public IGenericRepository<T> GenericRepository<T>() where T : class
            {
                IGenericRepository<T> repo = new GenericRepository<T>(_context);
                return repo;
            }

            public async Task Save()
            {
                await _context.SaveChangesAsync();
            }

        private bool disposed = false;

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
        private void Dispose(bool disposing)
        {
            if (!this.disposed)
            {
                if (disposing)
                {
                    _context.Dispose();
                }
            }
            this.disposed = true;
        }

    }
}
