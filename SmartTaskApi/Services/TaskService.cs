using SmartTaskApi.Models;

namespace SmartTaskApi.Services
{
    public class TaskService
    {
        public void EnrichTask(TaskItem task)
        {
            task.Priority = GetPriority(task.Description);
            task.Summary = GenerateSummary(task.Description);
        }

        private string GetPriority(string description)
        {
            if (string.IsNullOrWhiteSpace(description))
                return "Low";

            description = description.ToLower();

            if (description.Contains("error") || description.Contains("fail"))
                return "High";

            if (description.Contains("slow"))
                return "Medium";

            return "Low";
        }

        private string GenerateSummary(string description)
        {
            if (string.IsNullOrWhiteSpace(description))
                return "";

            return description.Length > 50
                ? description.Substring(0, 50) + "..."
                : description;
        }
    }
}