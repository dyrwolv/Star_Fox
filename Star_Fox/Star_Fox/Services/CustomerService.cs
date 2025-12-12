using Star_Fox.Models;

namespace Star_Fox.Services
{
    public class CustomerService
    {
        private readonly StarFoxContext _context;
        public CustomerService(StarFoxContext context)
        {
            _context = context;
        }
    }
}
