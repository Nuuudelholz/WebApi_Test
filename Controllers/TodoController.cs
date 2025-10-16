using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HelloApi.Controllers
{
    public class TodoItem
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public bool IsDone { get; set; }
    }

    [Route("api/[controller]")]
    [ApiController]
    public class TodoController : ControllerBase
    {
        private static readonly List<TodoItem> _todos = new()
        {
            new TodoItem{Id = 1, Title = "Выучить ASP.NET Core", IsDone = false },
            new TodoItem{Id = 2, Title = "Создать свой первый API", IsDone = true }
        };

        [HttpGet]
        public IEnumerable<TodoItem> GetAll()
        {
            return _todos;
        }

        [HttpGet("{id}")]
        public ActionResult<TodoItem> GetById(int id)
        {
            var todo = _todos.FirstOrDefault(t => t.Id == id);
            if (todo is null)
                return NotFound();

            return todo;
        }

        [HttpPost]
        public ActionResult<TodoItem> Create(TodoItem newTodo)
        {
            var nextId = _todos.Any() ? _todos.Max(t => t.Id) + 1 : 1;
            newTodo.Id = nextId;

            _todos.Add(newTodo);
            return CreatedAtAction(nameof(GetById), new { id = newTodo.Id }, newTodo);
        }

        [HttpPut("{id}")]
        public IActionResult MarkAsDone(int id)
        {
            var todo = _todos.FirstOrDefault(t => t.Id == id);
            if (todo is null)
                return NotFound();

            todo.IsDone = true;
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var todo = _todos.FirstOrDefault(t => t.Id == id);
            if (todo is null)
                return NotFound();

            _todos.Remove(todo);
            return NoContent();
        }
    }
}
