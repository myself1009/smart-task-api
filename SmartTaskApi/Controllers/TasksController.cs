using Microsoft.AspNetCore.Mvc;
using SmartTaskApi.Data;
using SmartTaskApi.Models;

namespace SmartTaskApi.Controllers
{
    [ApiController]
    [Route("tasks")]
    public class TasksController : ControllerBase
    {
        private readonly TaskRepository _repo;

        public TasksController(TaskRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_repo.GetAll());
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var task = _repo.GetById(id);
            if (task == null) return NotFound();
            return Ok(task);
        }

        [HttpPost]
        public IActionResult Create(TaskItem task)
        {
            var created = _repo.Add(task);
            return Ok(created);
        }
    }
}
