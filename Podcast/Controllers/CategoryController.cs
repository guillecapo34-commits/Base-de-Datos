using Microsoft.AspNetCore.Mvc;
using Podcast.Models;
using Podcast.Repositories;

namespace Podcast.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryRepository _repo;
        public CategoryController(ICategoryRepository repo)
        {
            this._repo = repo;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            IEnumerable<Category> categories = await this._repo.GetAllAsync();
            return this.Ok(categories);
        }
        [HttpPost]
        public async Task<IActionResult> Insert(Category category)
        {
            int id = await this._repo.InsertAsync(category);
            return this.Ok(new { id_category_new = id });
        }
    }
}
