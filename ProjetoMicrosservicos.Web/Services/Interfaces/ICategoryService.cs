using ProjetoMicrosservicos.Web.Models;

namespace ProjetoMicrosservicos.Web.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<IEnumerable<CategoryViewModel>> GetAllCategories();
    }
}
