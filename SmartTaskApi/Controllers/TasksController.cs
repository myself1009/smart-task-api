using Microsoft.AspNetCore.Mvc;
using SmartTaskApi.Data;
using SmartTaskApi.Models;
using SmartTaskApi.Services;

namespace SmartTaskApi.Controllers
{
    [ApiController]
    [Route("tasks")]
    public class TasksController : ControllerBase
    {
        private readonly TaskRepository _repo;
        private readonly TaskService _taskService;

        public TasksController(TaskRepository repo, TaskService taskService)
        {
            _repo = repo;
            _taskService = taskService;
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
            _taskService.EnrichTask(task);

            var created = _repo.Add(task);
            return Ok(created);
        }


      
    }
}
