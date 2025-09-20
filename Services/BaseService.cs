using LibraryApp.Configurations;

namespace LibraryApp.Services
{
    public abstract class BaseService
    {
        protected AppDbContext _context;
        public BaseService(AppDbContext context)
        {
            _context = context;
        }
    }
}
