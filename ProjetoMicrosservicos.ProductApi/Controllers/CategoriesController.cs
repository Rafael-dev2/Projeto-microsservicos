using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProjetoMicrosservicos.ProductApi.DTOs;
using ProjetoMicrosservicos.ProductApi.Roles;
using ProjetoMicrosservicos.ProductApi.Services;

namespace ProjetoMicrosservicos.ProductApi.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryService _categoryService;

    public CategoriesController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CategoryDTO>>> GetAll()
    {
        var categories = await _categoryService.GetCategories();

        if (categories == null || !categories.Any())
            return NotFound("Categories not found");

        return Ok(categories);
    }

    [HttpGet("products")]
    public async Task<ActionResult<IEnumerable<CategoryDTO>>> GetCategoriesProducts()
    {
        var categoriesProducts = await _categoryService.GetCategoriesProducts();
        if (categoriesProducts == null || !categoriesProducts.Any())
            return NotFound("Categories with products not found");
        return Ok(categoriesProducts);
    }

    [HttpGet("{id:int}", Name = "GetCategory")]
    public async Task<ActionResult<CategoryDTO>> GetCategory(int id)
    {
        var category = await _categoryService.GetCategoryById(id);
        if (category == null)
            return NotFound("Category not found");
        return Ok(category);
    }

    [HttpPost]
    public async Task<ActionResult> AddCategory([FromBody] CategoryDTO categoryDTO)
    {
        if (categoryDTO == null)
            return BadRequest("Invalid Data");

        await _categoryService.AddCategory(categoryDTO);

        return new CreatedAtRouteResult("GetCategory", new { id = categoryDTO.CategoryId }, categoryDTO);
    }

    [HttpPut]
    public async Task<ActionResult> UpdateCategory(int id, [FromBody] CategoryDTO categoryDTO)
    {
        if (categoryDTO.CategoryId != id)
            return BadRequest();

        if (categoryDTO == null)
            return BadRequest();

        await _categoryService.UpdateCategory(categoryDTO);

        return Ok(categoryDTO);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Role.Admin)]
    public async Task<ActionResult<CategoryDTO>> DeleteCategory(int id)
    {
        var categoryDTO = await _categoryService.GetCategoryById(id);

        if (categoryDTO == null)
            return NotFound("Category not found");

        await _categoryService.RemoveCategory(id);

        return Ok(categoryDTO);
    }
}
