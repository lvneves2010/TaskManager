using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TaskApi.Models; // importa a classe TaskItem

namespace TaskApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private static List<TaskItem> tasks = new List<TaskItem>
        {
            new TaskItem { Id = 1, Title = "Estudar C#", IsDone = false },
            new TaskItem { Id = 2, Title = "Ler sobre Angular", IsDone = true }
        };

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(tasks);
        }

        [HttpPost]
        public IActionResult Post(TaskItem newTask)
        {
            // se não mandaram título, rejeita
            if (string.IsNullOrWhiteSpace(newTask.Title))
                return BadRequest("Title is required");

            // gera Id simples (pegando maior Id atual + 1)
            newTask.Id = tasks.Any() ? tasks.Max(t => t.Id) + 1 : 1;

            tasks.Add(newTask);

            return CreatedAtAction(nameof(Get), new { id = newTask.Id }, newTask);
        }

        [HttpPut("{id}")]
        public IActionResult Put(int id, TaskItem updatedTask)
        {
            var task = tasks.FirstOrDefault(t => t.Id == id);
            if (task == null)
                return NotFound($"Task with Id={id} not found");

            if (string.IsNullOrWhiteSpace(updatedTask.Title))
                return BadRequest("Title is required");

            // Atualiza os campos
            task.Title = updatedTask.Title;
            task.IsDone = updatedTask.IsDone;

            return Ok(task);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var task = tasks.FirstOrDefault(t => t.Id == id);
            if (task == null)
                return NotFound($"Task with Id={id} not found");

            tasks.Remove(task);

            return NoContent(); // retorno padrão quando algo é deletado
        }


    }
}
