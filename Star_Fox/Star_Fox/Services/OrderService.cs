using Star_Fox.Models;
using Microsoft.EntityFrameworkCore;

namespace Star_Fox.Services
{
    public class OrderService
    {
        private readonly StarFoxContext _context;

        public OrderService(StarFoxContext context) => _context = context;

        public async Task<Order?> GetByIdAsync(int id)
        {
            var query =
                from o in _context.Orders.AsNoTracking()
                where o.OrderId == id
                select o;
            return await query.FirstOrDefaultAsync();
        }
        public async Task<List<Order>> GetAllAsync()
        {
            var query =
                from o in _context.Orders.AsNoTracking()
                orderby o.OrderId
                select o;
            return await query.ToListAsync();
        }
        public async Task CreateAsync(Order order)
        {
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateAsync(Order order)
        {
            var target =
                await (from o in _context.Orders
                       where o.OrderId == order.OrderId
                       select o).FirstOrDefaultAsync();

            if (target is null)
                throw new InvalidOperationException("Order not found");

            target.CustomerId = order.CustomerId;
            target.ProductId = order.ProductId;
            target.Quantity = order.Quantity;
            target.UnitPrice = order.UnitPrice;
            target.OrderDate = order.OrderDate;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var target =
                await (from o in _context.Orders
                       where o.OrderId == id
                       select o).FirstOrDefaultAsync();

            if (target is null) return;

            _context.Orders.Remove(target);
            await _context.SaveChangesAsync();
        }
    }
}