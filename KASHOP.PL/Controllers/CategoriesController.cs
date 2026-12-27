using KASHOP.BLL.Services;
using KASHOP.DAL;
using KASHOP.DAL.Data;
using KASHOP.DAL.Dto;
using KASHOP.DAL.Models;
using KASHOP.DAL.Repository;
using KASHOP.PL.Resources;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using System.Security.Claims;
using System.Threading.Tasks;

namespace KASHOP.PL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CategoriesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IStringLocalizer<SharedResources> _localizer;
        private readonly ICategoryService _categoryService;
        public CategoriesController(ApplicationDbContext context, IStringLocalizer<SharedResources> localizer, ICategoryService categoryService)
        {
            _context = context;
            _localizer = localizer;
            _categoryService = categoryService;
        }
        [HttpGet]
        public async Task<IActionResult> Index( )
        {
         
            var result  = await _categoryService.GetAllCategories( );
            return result.Success ? Ok( result ) : BadRequest(result);
        }
        [HttpPost("")]
        public async Task<IActionResult> Create(CategoryRequest request)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            
            var result = await _categoryService.CreateCategory(request, userId);

            return result.Success ? Ok(result) : BadRequest(result);
        }
        [HttpGet("{id}")]
        public async   Task<IActionResult> GetById(int id)
        {
            var result = await _categoryService.GetCategory(c => c.Id == id);
            return result.Success ? Ok(result) : NotFound(result);
        }
        [HttpDelete("{id}")]        
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _categoryService.DeleteCategory(id);
            return result.Success ? Ok(result) : NotFound(result);
        }
    }
}
