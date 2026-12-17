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
        private readonly HttpClient _httpClient;

        public CrudOpController(StoreDbContext storeDbContext, HttpClient httpClient)
        {
            this.storeDbContext = storeDbContext;
            _httpClient = httpClient;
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

        [Route("AddCategoryTwo")]
        [HttpPost]
        public async Task<IActionResult> AddCategoryTwo([FromBody] CreateCategoryRequestDto categorydto)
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
            //var request = new HttpRequestMessage(HttpMethod.Post, "https://localhost:5290/api/DarbarAndCoCrud/addCategory");
            var response = await _httpClient.PostAsJsonAsync("http://localhost:5290/api/DarbarAndCoCrud/addCategory", category);
            var responseContent = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode)
            {
                return StatusCode((int)response.StatusCode, responseContent);
            }
            return Ok(responseContent);
        }
    }
}
