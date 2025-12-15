using Star_Fox.Models;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Star_Fox.Services
{
    public class ProductsServices
    {
        private readonly StarFoxContext _context;

        public ProductsServices(StarFoxContext context) => _context = context;

        public async Task<Product?> GetByIdAsync(int id)
        {
            var query =
                from p in _context.Products.AsNoTracking()
                where p.ProductId == id
                select p;
            return await query.FirstOrDefaultAsync();
        }

        public async Task<List<Product>> GetAllAsync()
        {
            var query =
                from p in _context.Products.AsNoTracking()
                orderby p.ProductId
                select p;
            return await query.ToListAsync();
        }

        public async Task CreateAsync(Product product)
        {
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Product product)
        {
            var target =
                await (from p in _context.Products
                       where p.ProductId == product.ProductId
                       select p).FirstOrDefaultAsync();

            if (target is null)
                throw new InvalidOperationException("Product not found");

            target.ProductName = product.ProductName;
            target.UnitPrice = product.UnitPrice;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var target =
                await (from p in _context.Products
                       where p.ProductId == id
                       select p).FirstOrDefaultAsync();

            if (target is null) return;

            _context.Products.Remove(target);
            await _context.SaveChangesAsync();
        }
    }
}