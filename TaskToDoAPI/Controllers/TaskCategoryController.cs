using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskToDoAPI.Context;
using TaskToDoAPI.DTO;
using TaskToDoAPI.Models;

namespace TaskToDoAPI.Controllers
{

    public class TaskCategoryController : BaseController
    {
        private readonly ApplicationDbContext _db;
        public TaskCategoryController(ApplicationDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<TaskCategory>>> Get()
        {
            var cats = await _db.taskCategories.ToListAsync();
            if (cats.Count() > 0)
            {
                return Ok(cats);
            }
            return Ok("No Data Found");
        }


        [HttpGet("int:id")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<CatWithoutList>> GetById(int id)
        {
            if (id <= 0)
            {
                return BadRequest();
            }

            var cat = await _db.taskCategories.FirstOrDefaultAsync(c => c.Id == id);
            if (cat == null)
            {
                return NotFound();
            }
            var catwithout = new CatWithoutList()
            {
                Id = cat.Id,
                Name = cat.Name,
            };
            //return Ok(cat);

            return Ok(catwithout);
        }
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<TaskCategory>> post(TaskCategory obj)
        {
            if (ModelState.IsValid)
            {
                await _db.taskCategories.AddAsync(obj);
                await _db.SaveChangesAsync();
                return Ok(obj);
            }
            return BadRequest();
        }
        //Update :

        [HttpPut("int:id")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public ActionResult<TaskCategory> Put(int id, CatWithoutList cat)
        {
            if (id <= 0)
            {
                return BadRequest();
            }
            var cate = _db.taskCategories.FirstOrDefault(c => c.Id == id);
            if (cate == null)
            {
                return BadRequest();
            }
            cate.Name = cat.Name;
            _db.taskCategories.Update(cate);
            _db.SaveChanges();
            return Ok(cate);
        }
        //Delete :

        [HttpDelete("int:id")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public ActionResult<TaskCategory> Delete(int id)
        {
            if (id <= 0)
            {
                return BadRequest();
            }
            var cat = _db.taskCategories.FirstOrDefault(c => c.Id == id);
            if (cat == null)
            {
                return NotFound();
            }
            _db.taskCategories.Remove(cat);
            _db.SaveChanges();
            return Ok(cat);
        }
    }
}