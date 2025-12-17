using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskToDoAPI.Context;
using TaskToDoAPI.DTO;
using TaskToDoAPI.Models;

namespace TaskToDoAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ToDoTaskController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public ToDoTaskController(ApplicationDbContext db)
        {
            _db = db;
        }


        //Get :
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult Get()
        {
            var todo = _db.todoTasks.ToList();
            if (todo.Count() > 0)
            {

                return Ok(todo);
            }
            return NotFound();
        }
        //Get by id:
        [HttpGet("int:id")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult Get(int id)
        {
            var todo = _db.todoTasks.Find(id);
            if (todo != null)
            {
                return Ok(todo);
            }
            return NotFound();
        }

        //create:
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult Create(TaskToDo task)
        {
            var todo = _db.todoTasks.Add(task);
            _db.SaveChanges();

            if (todo != null)
            {
                return Ok(todo);
            }
            return NotFound();
        }

        //delete:
        [HttpDelete("int:id")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult Delete(int id)
        {
            var todo = _db.todoTasks.Find(id);
            if (todo != null)
            {
                _db.todoTasks.Remove(todo);
                _db.SaveChanges();
                return Ok(todo);
            }
            return NotFound();
        }

        //update:
        [HttpPut("int:id")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public ActionResult Put(int id, TaskToDo task)
        {
            if (id != task.Id)
            {
                return BadRequest();
            }

            _db.Entry(task).State = EntityState.Modified;
            _db.SaveChanges();

            return Ok(task);
        }









    }
}
