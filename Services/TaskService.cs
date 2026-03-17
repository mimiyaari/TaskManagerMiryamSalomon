using System.Text.Json;
using TaskManagerApi.Models;

namespace TaskManagerApi.Services
{
    public class TaskService
    {
        private readonly string _filePath = "tasks.json";
        private List<TaskItem> _tasks = new();

        public TaskService()
        {
            if (File.Exists(_filePath))
            {
                var json = File.ReadAllText(_filePath);
                _tasks = JsonSerializer.Deserialize<List<TaskItem>>(json) ?? new List<TaskItem>();
            }
        }

        // מחזירה משימה לפי ID
        public TaskItem? GetById(int id)
        {
            return _tasks.FirstOrDefault(t => t.Id == id);
        }

        private void SaveToFile()
        {
            var json = JsonSerializer.Serialize(_tasks, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_filePath, json);
        }

        public List<TaskItem> GetAll() => _tasks;

        public TaskItem Add(TaskItem task)
        {
            int nextId = _tasks.Any() ? _tasks.Max(t => t.Id) + 1 : 1;
            task.Id = nextId;
            _tasks.Add(task);
            SaveToFile();
            return task;
        }

        public bool Update(int id, TaskItem updatedTask)
        {
            var existingTask = _tasks.FirstOrDefault(t => t.Id == id);
            if (existingTask == null) return false;

            existingTask.Title = updatedTask.Title;
            existingTask.Description = updatedTask.Description;
            existingTask.Priority = updatedTask.Priority;
            existingTask.DueDate = updatedTask.DueDate;
            existingTask.Status = updatedTask.Status;

            SaveToFile();
            return true;
        }

        public bool Delete(int id)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == id);
            if (task == null) return false;

            _tasks.Remove(task);
            SaveToFile();
            return true;
        }
    }
}