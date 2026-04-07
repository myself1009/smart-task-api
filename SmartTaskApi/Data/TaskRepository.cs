using SmartTaskApi.Models;

namespace SmartTaskApi.Data
{
    public class TaskRepository
    {
        private readonly List<TaskItem> _tasks = new();
        private int _id = 1;

        public List<TaskItem> GetAll() => _tasks;

        public TaskItem GetById(int id) =>
            _tasks.FirstOrDefault(t => t.Id == id);

        public TaskItem Add(TaskItem task)
        {
            task.Id = _id++;
            _tasks.Add(task);
            return task;
        }
    }
}
