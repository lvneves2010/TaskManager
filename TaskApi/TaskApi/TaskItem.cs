namespace TaskApi.Models
{
    public class TaskItem
    {
        public int Id { get; set; }          // identificador único
        public string Title { get; set; }    // título da tarefa
        public bool IsDone { get; set; }     // se está concluída ou não
    }
}
