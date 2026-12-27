using KASHOP.DAL;
using KASHOP.DAL.Dto;
using KASHOP.DAL.Models;
using KASHOP.DAL.Repository;
using Mapster;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace KASHOP.BLL.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;
        public CategoryService(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

      
        public async Task<Result<List<CategoryResponse>>> GetAllCategories()
        {
            //var lang = CultureInfo.CurrentUICulture.Name;
            try
            {
                var catiegories = await _categoryRepository.getAllAsync(
                    new string[] { nameof(Category.Translations), "createdBy" });
                return new Result<List<CategoryResponse>>
                {
                    Success = true,
                    Message = "Success",
                    Data = catiegories.Adapt<List<CategoryResponse>>()
                };
            } catch (Exception ex) {
                return new Result<List<CategoryResponse>>
                {
                    Success = false,
                    Message = ex.InnerException.Message

                };
            }

            //var response = catiegories.BuildAdapter().AddParameters("lang", lang).AdaptToType <List <CategoryResponse>>();
            //foreach (var category in catiegories)
            //{

            //    category.Translations=category.Translations.Where(t=>t.Language==lang).ToList();
            //}
           
        }

        public async Task<Result<CategoryResponse>> GetCategory(Expression<Func<Category, bool>> filtter)
        {
            try
            {
                var category = await _categoryRepository.GetOne(filtter, new string[]
                {
                nameof(Category.Translations)
                });
                if (category == null)
                {

                    return new Result<CategoryResponse>
                    {
                        Success = false,
                        Message = "category not found "
                    };
                }
                return new Result<CategoryResponse>
                {
                    Success = true,
                    Message = "Success",
                    Data = category.Adapt<CategoryResponse>()
                };
            }
            catch (Exception ex) {
                return new Result<CategoryResponse>
                {
                    Success = false,
                    Message = ex.InnerException.Message
                };
            
            };
        }

        public async Task<Result<CategoryResponse>> CreateCategory(CategoryRequest categoryRequest, string userId)
        {
            try
            {
                var category = categoryRequest.Adapt<Category>();
                  category.createdById = userId;

               
                await _categoryRepository.createAsync(category);

            
                var createdCategory = await _categoryRepository.GetOne(
                    c => c.Id == category.Id,
                    new string[] { "createdBy", nameof(Category.Translations) }
                );

                return new Result<CategoryResponse>
                {
                    Success = true,
                    Message = "Category created successfully",
                    Data = createdCategory.Adapt<CategoryResponse>()
                };
            }
            catch (Exception ex)
            {
                return new Result<CategoryResponse>
                {
                    Success = false,
                    Message = ex.InnerException?.Message ?? ex.Message
                };
            }
        }

        public async Task<Result<bool>> DeleteCategory(int Id)
        {
            try
            {
                var category = await _categoryRepository.GetOne(c => c.Id == Id);
                if (category == null) return new Result<bool>
                {
                    Success = false,
                    Message = "category not found",
                    Data = false

                };
                var deleted = await _categoryRepository.DeleteAsync(category);
                return new Result<bool>
                {


                    Success = deleted,

                    Message = deleted ? "Success" : "Faild to delete category",
                    Data = deleted
                };

            }
            catch (Exception ex)
            {

                return new Result<bool>
                {

                    Success = false,
                    Message = ex.InnerException.Message,
                    Data = false
                };
            }

        }
    }
}
