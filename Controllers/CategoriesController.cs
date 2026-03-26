using AutoMapper;
using LibraryManagementTask.Data.CategoriesDtos;
using LibraryManagementTask.Models;
using LibraryManagementTask.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementTask.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class CategoriesController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ICategoriesService _categoriesService;
        private readonly IMapper _mapper;
        public CategoriesController(AppDbContext context, ICategoriesService categoriesService, IMapper mapper = null)
        {
            _context = context;
            _categoriesService = categoriesService;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var categories = await _categoriesService.GetAllCategoriesAsync();
            var dto = _mapper.Map<IEnumerable<CategoriesDetailsDto>>(categories);
            return Ok(dto);
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromForm] CategoriesCreateDto category)
        {
            var newCategory = _mapper.Map<Category>(category);
            await _categoriesService.CreateCategoryAsync(newCategory);
            return Ok(newCategory);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromForm] CategoriesDetailsDto category)
        {
            var existingCategory = await _categoriesService.GetCategoryByIdAsync(id);
            if (existingCategory == null)
            {
                return NotFound();
            }
            var updatedCategory = _mapper.Map(category, existingCategory);
            await _categoriesService.UpdateCategoryAsync(updatedCategory);
            //existingCategory.Name = category.Name;
            //existingCategory.Description = category.Description;
            return Ok(existingCategory);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existingCategory = await _categoriesService.GetCategoryByIdAsync(id);
            if (existingCategory == null)
            {
                return NotFound();
            }
            await _categoriesService.DeleteCategoryAsync(existingCategory);
            return Ok(existingCategory);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var category = _categoriesService.GetCategoryByIdAsync(id);
            if (category == null)
            {
                return NotFound();
            }
            return Ok(category);
        }
    }
  }

