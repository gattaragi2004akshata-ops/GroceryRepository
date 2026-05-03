using GroceryTracker.Application.Services;
using GroceryTracker.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace GroceryTracker.ApI.Controllers
{
    [ApiController]
    [Route("api/tasks")]
    public class GroceryTaskController : ControllerBase
    {
        private readonly GroceryService _service;

        public GroceryTaskController(GroceryService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Add(GroceryTask task)
        {
            await _service.AddTask(task);
            return Ok();
        }

        [HttpGet("{userId}")]
        public async Task<IActionResult> Get(int userId)
        {
            return Ok(await _service.GetTasks(userId));
        }
    }
}
