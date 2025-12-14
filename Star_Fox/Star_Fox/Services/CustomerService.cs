using Star_Fox.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;

namespace Star_Fox.Services
{
    public class CustomerService
    {

        private readonly StarFoxContext _context;

        public CustomerService(StarFoxContext context) => _context = context;


        /* converted methods to async linq query syntax */

        public async Task<Customer?> GetByIdAsync(int id)
            {

            var customerQuery =
                from c in _context.Customers.AsNoTracking()
                where c.CustomerId == id
                select c;
            return await customerQuery.FirstOrDefaultAsync();
        }

        public async Task<List<Customer>> GetAllAsync()
        {
            var customerQuery =
                from c in _context.Customers.AsNoTracking()
                orderby c.CustomerId
                select c;
            return await customerQuery.ToListAsync();
        }

        public async Task CreateAsync(Customer customer)
        {
            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();
        }

       
        public async Task UpdateAsync(Customer customer)
        {
            var target =
                await (from c in _context.Customers
                       where c.CustomerId == customer.CustomerId
                       select c).FirstOrDefaultAsync();

            if (target is null)
                throw new InvalidOperationException("Customer not found");

            target.FirstName = customer.FirstName;
            target.LastName = customer.LastName;
            target.Email = customer.Email;

            await _context.SaveChangesAsync();
        }


        public async Task DeleteAsync(int id)
        {
            var target =
                await (from c in _context.Customers
                       where c.CustomerId == id
                       select c).FirstOrDefaultAsync();

            if (target is null) return;

            _context.Customers.Remove(target);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateFirstNameAsync(int customerId, string newFirstName)
        {
            var target =
                await (from c in _context.Customers
                       where c.CustomerId == customerId
                       select c).FirstOrDefaultAsync();

            if (target is null)
                throw new InvalidOperationException("Customer not found");

            target.FirstName = newFirstName;
            await _context.SaveChangesAsync();
        }

        public async Task UpdateLastNameAsync(int customerId, string newLastName)
        {
            var target =
                await (from c in _context.Customers
                       where c.CustomerId == customerId
                       select c).FirstOrDefaultAsync();

            if (target is null)
                throw new InvalidOperationException("Customer not found");

            target.LastName = newLastName;
            await _context.SaveChangesAsync();
        }
        public async Task UpdateEmailAsync(int customerId, string newEmail)
        {
            var target =
                await (from c in _context.Customers
                       where c.CustomerId == customerId
                       select c).FirstOrDefaultAsync();

            if (target is null)
                throw new InvalidOperationException("Customer not found");

            target.Email = newEmail;
            await _context.SaveChangesAsync();
        }


    }
}
