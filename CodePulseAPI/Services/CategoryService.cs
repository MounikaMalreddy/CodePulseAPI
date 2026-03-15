using CodePulseAPI.Data;
using CodePulseAPI.Interfaces;
using CodePulseAPI.Models.Domain;
using Microsoft.EntityFrameworkCore;

namespace CodePulseAPI.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ApplicationDbContext dbContext;

        public CategoryService(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<Category> CreateCategoryAsync(Category category)
        {
            await dbContext.Category.AddAsync(category);
            await dbContext.SaveChangesAsync();
            return category;
        }

        public async Task<Category?> DeleteCategoryAsync(Guid id)
        {
            var category = await dbContext.Category.FirstOrDefaultAsync(x => x.Id == id);
            if (category == null)
                return null;
            dbContext.Category.Remove(category);
            await dbContext.SaveChangesAsync();
            return category;
        }

        public async Task<IEnumerable<Category>> GetAllCategoriesAsync()
        {
            return await dbContext.Category.ToListAsync();
        }

        public async Task<Category?> GetCategoryByIdAsync(Guid id)
        {
            return await dbContext.Category.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Category> UpdateCategoryAsync(Category category)
        {
            var categoryToUpdate = dbContext.Category.FirstOrDefault(x => x.Id == category.Id);
            if (categoryToUpdate is null)
                return null;
            dbContext.Entry(categoryToUpdate).CurrentValues.SetValues(category);
            await dbContext.SaveChangesAsync();
            return category;
        }
    }
}
