using LibraryManagementTask.Models;

namespace LibraryManagementTask.Services
{
    public interface ICategoriesService
    {
        Task<IEnumerable<Category>> GetAllCategoriesAsync();
          Task<Category> GetCategoryByIdAsync(int id);
            Task<Category> CreateCategoryAsync(Category category);
            Task<Category> UpdateCategoryAsync(Category category);
            Task<Category> DeleteCategoryAsync(Category category);
    }
}
