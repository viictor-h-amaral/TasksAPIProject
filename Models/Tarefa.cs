namespace TasksAPIProject.Models
{
    public class Tarefa
    {
        public long Id { get; set; }
        public required string Titulo { get; set; }
        public string? Descricao { get; set; }
        public DateTime Data { get; set; }
        public required StatusTarefa Status { get; set; }
    }
}
