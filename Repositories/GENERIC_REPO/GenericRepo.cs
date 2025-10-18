
using Microsoft.EntityFrameworkCore;
using SchoolDemo.ApplicationDbContextFolder;

namespace SchoolDemo.Repositories.GENERIC_REPO
{
    public class GenericRepo<T> : IGenericRepo<T> where T : class
    {
        protected readonly AppDbContext _context;
        public GenericRepo(AppDbContext context)
        {  _context = context; }
        public async Task Add(T entity)
        {
            await _context.Set<T>().AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public void Delete(T entity)
        {
            _context.Set<T>().Remove(entity);
        }

        public async Task<T> Get(int id)
        {
            var quere = await _context.Set<T>().FindAsync(id);
            if (quere == null)
                return null;
            return quere;
        }

        public async Task<List<T>> GetAll()
        {
            return await _context.Set<T>().ToListAsync();
        }

        public void Update(T entity)
        {
            _context.Set<T>().Update(entity);
            _context.SaveChangesAsync();
        }
    }
}
