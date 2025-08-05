using Microsoft.AspNetCore.Mvc;
using Mysqlx;
using TasksAPIProject.DBConection;
using TasksAPIProject.Models;
using ZstdSharp;

namespace TasksAPIProject.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TarefasController : ControllerBase
    {
        private readonly TasksAppContext _context;

        public TarefasController(TasksAppContext context)
        {
            _context = context;
        }


        #region GET



        [HttpGet(Name = "GetTasks")]
        public IActionResult GetAll()
        {
            return Ok(_context.Tarefas.ToList());
        }



        [HttpGet("id/{id}", Name = "GetTasksById")]
        public IActionResult GetById(long id)
        {
            var tarefa = _context.Tarefas.FirstOrDefault(t => t.Id == id);

            if (tarefa == null)
                return NotFound();

            return Ok(tarefa);
        }



        [HttpGet("title/{title}", Name = "GetByTitle")]
        public IActionResult GetByTitle(string title)
        {
            var tarefas = _context.Tarefas.Where(t => t.Titulo.Contains(title) || title.Contains(t.Titulo));

            if (tarefas == null || !tarefas.Any())
                return NotFound();

            return Ok(tarefas);
        }



        [HttpGet("date/{date}", Name = "GetByDate")]
        public IActionResult GetByDate(DateTime date)
        {
            var tarefas = _context.Tarefas.Where(t => t.Data == date);

            if (tarefas == null || !tarefas.Any())
                return NotFound();

            return Ok(tarefas);
        }



        [HttpGet("status/{status}", Name = "GetByStatus")]
        public IActionResult GetByStatus(StatusTarefa status)
        {
            var tarefas = _context.Tarefas.Where(t => t.Status == status);

            if (tarefas == null || !tarefas.Any())
                return NotFound();

            return Ok(tarefas);
        }



        #endregion GET


        #region DELETE



        [HttpDelete("delete/{id}", Name = "DeleteTask")]
        public IActionResult DeleteTask(long id)
        {
            var tarefa = _context.Tarefas.FirstOrDefault(t => t.Id == id);

            if (tarefa == null)
                return NotFound();

            _context.Tarefas.Remove(tarefa);
            _context.SaveChanges();
            return Ok(tarefa);
        }



        #endregion DELETE


        #region UPDATE



        [HttpPut("put/{id}", Name = "ALterTask")]
        public IActionResult AlterTask(int id, Tarefa tarefa)
        {
            var tarefaBanco = _context.Tarefas.FirstOrDefault(t => t.Id == id);

            if (tarefa == null)
                return NotFound();

            tarefaBanco.Titulo = tarefa.Titulo;
            tarefaBanco.Descricao = tarefa.Descricao;
            tarefaBanco.Data = tarefa.Data;
            tarefaBanco.Status = tarefa.Status;

            _context.Tarefas.Update(tarefaBanco);
            _context.SaveChanges();

            return Ok(tarefa);
        }



        #endregion POST


        #region INSERT



        [HttpPost("post", Name = "Insert")]
        public IActionResult Insert(Tarefa tarefa)
        {
            if (tarefa == null)
                throw new Exception("Erro");

            _context.Tarefas.Add(tarefa);
            _context.SaveChanges();

            return Ok(tarefa);
        }



        #endregion INSERT
    }
}
