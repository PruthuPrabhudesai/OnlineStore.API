using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineStore.API.Data;
using OnlineStore.API.DTOs.CRUDProdOps;
using OnlineStore.API.Models;

namespace OnlineStore.API.Controllers.CRUDProdOps
{
    [Route("api/[controller]")]
    [ApiController]
    public class CrudOpController : ControllerBase
    {
        private readonly StoreDbContext storeDbContext;

        public CrudOpController(StoreDbContext storeDbContext)
        {
            this.storeDbContext = storeDbContext;
        }

        [Route("AddCategory")]
        [HttpPost]
        public async Task<IActionResult> AddCategory([FromBody] CreateCategoryRequestDto categorydto)
        {
            var category = new Category
            {
                Id = Guid.NewGuid(),
                Name = categorydto.Name,
                Slug = categorydto.Slug,
                Description = categorydto.Description,
                ParentCategoryId = categorydto.ParentCategoryId,
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow
            };

            await storeDbContext.Categories.AddAsync(category);
            await storeDbContext.SaveChangesAsync();

            return Ok("Category Added");
        }   
    }
}
