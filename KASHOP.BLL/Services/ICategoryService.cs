using KASHOP.DAL;
using KASHOP.DAL.Dto;
using KASHOP.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace KASHOP.BLL.Services
{
    public interface ICategoryService
    {
        Task <Result <List<CategoryResponse>>> GetAllCategories( );
        Task <Result<CategoryResponse>> CreateCategory(CategoryRequest categoryRequest, string userId);
        Task <Result<CategoryResponse>> GetCategory (Expression<Func<Category, bool>> filtter);
        Task<Result<bool>> DeleteCategory(int Id);
    }
}
