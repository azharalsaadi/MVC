
using System.ComponentModel.DataAnnotations;

namespace TaskSystem.Models
{
    public class TaskCategory
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }

        public ICollection<TodoTask> Tasks { get; set; } = new HashSet<TodoTask>();

    }
}
