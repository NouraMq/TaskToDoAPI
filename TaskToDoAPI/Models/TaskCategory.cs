namespace TaskToDoAPI.Models
{
    public class TaskCategory
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime CreatedAt { get; set; }

        public IEnumerable<TaskToDo> todoTasks { get; set; } = new HashSet<TaskToDo>();
    }
}
        
    

