using Microsoft.EntityFrameworkCore;
using OnlineStoreAPI.Data;
using OnlineStoreAPI.Models;
using OnlineStoreAPI.Models.Entities;

namespace OnlineStoreAPI.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly OnlineStoreContext _context;

        public CategoryService(OnlineStoreContext context)
        {
            _context = context;
        }

        public async Task<List<Category>> GetAll()
        {
            return await _context.Categories.ToListAsync();
        }

        public async Task<Category> GetById(int id)
        {
            return await _context.Categories.FindAsync(id);
        }

        public async Task<Category> Create(Category category)
        {
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            return category;
        }

        public async Task<Category> Update(int id, Category category)
        {
            var existing = await _context.Categories.FindAsync(id);

            if (existing == null)
                return null;

            existing.Name = category.Name;

            await _context.SaveChangesAsync();

            return existing;
        }

        public async Task<bool> Delete(int id)
        {
            var category = await _context.Categories.FindAsync(id);

            if (category == null)
                return false;

            _context.Categories.Remove(category);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}