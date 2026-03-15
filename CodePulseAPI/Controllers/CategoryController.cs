using CodePulseAPI.Interfaces;
using CodePulseAPI.Models.Domain;
using CodePulseAPI.Models.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CodePulseAPI.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            this.categoryService = categoryService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCategories()
        {
            var categories = await categoryService.GetAllCategoriesAsync();
            if (categories == null || !categories.Any())
                return NotFound("No categories found.");
            return Ok(categories);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCategoryById([FromRoute] Guid id)
        {
            var category = await categoryService.GetCategoryByIdAsync(id);
            if (category == null)
                return NotFound($"No category found with id: {id}");
            return Ok(category);
        }
        [HttpPost]
        public async Task<IActionResult> CreateCategory([FromBody] AddCategoryRequestDto request)
        {
            var category = new Category { Name = request.Name, UrlHandle = request.UrlHandle };
            var createdCategory = await categoryService.CreateCategoryAsync(category);
            return Ok(createdCategory);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCategory([FromRoute] Guid id, [FromBody] AddCategoryRequestDto request)
        {
            var category = new Category { Id = id, Name = request.Name, UrlHandle = request.UrlHandle };
            var updatedCategory = await categoryService.UpdateCategoryAsync(category);
            if (updatedCategory is null)
                return NotFound($"No category found with id: {category.Id}");
            return Ok(updatedCategory);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory([FromRoute] Guid id)
        {
            var deletedCategory = await categoryService.DeleteCategoryAsync(id);
            if (deletedCategory is null)
                return NotFound($"No category found with id: {id}");
            return Ok(deletedCategory);
        }
    }
}
