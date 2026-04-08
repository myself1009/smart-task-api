using SmartTaskApi.Models;

namespace SmartTaskApi.Data
{
    public class TaskRepository
    {
        private readonly TaskDbContext _context;

        public TaskRepository(TaskDbContext context)
        {
            _context = context;
        }

        public List<TaskItem> GetAll() => _context.Tasks.ToList();

        public TaskItem GetById(int id) =>
            _context.Tasks.FirstOrDefault(t => t.Id == id);

        public TaskItem Add(TaskItem task)
        {
            _context.Tasks.Add(task);
            _context.SaveChanges();
            return task;
        }
    }
}
