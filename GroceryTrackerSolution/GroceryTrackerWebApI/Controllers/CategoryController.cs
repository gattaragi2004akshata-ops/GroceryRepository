using GroceryTracker.Domain.Entities;
using GroceryTracker.Infrastructure.Repositories.Implementations;
using Microsoft.AspNetCore.Mvc;

namespace GroceryTracker.ApI.Controllers
{
    [ApiController]
    [Route("api/category")]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryRepository _repo;

        public CategoryController(ICategoryRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await _repo.GetAll());
        }

        [HttpPost]
        public async Task<IActionResult> Add(Category category)
        {
            await _repo.Add(category);
            return Ok();
        }

        
    }
}
