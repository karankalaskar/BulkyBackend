using Bulky.Models;
using Bulky.DataAccess.Repository.IRepository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Bulky.Utilities;

namespace Bulkyweb.Controllers
{
    [Authorize(Roles = SD.Role_Admin)]
    [ApiController] 
    [Route("api/[controller]")]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryRepository _db;
        public CategoryController(ICategoryRepository db)
        {
            _db = db;
        }

        
        [HttpGet]
        public IActionResult GetAll()
        {
            var categories = _db.GetAll();
            return Ok(categories);
        }

         
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var category = _db.Get(id);
            if (category == null) return NotFound(new { message = "Category not found" });
            return Ok(category);
        }

 
        [HttpPost]
        public IActionResult Create([FromBody] Category obj)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _db.Add(obj);
            _db.Save();
            return Ok(new { success = true, message = "Category created successfully", data = obj });
        }

 
        [HttpPut("{id}")]
        public IActionResult Edit(int id, [FromBody] Category obj)
        {
            if (id != obj.Id) return BadRequest(new { message = "Id mismatch" });

            var existing = _db.Get(id);
            if (existing == null) return NotFound(new { message = "Category not found" });

            _db.Update(obj);
            _db.Save();
            return Ok(new { success = true, message = "Category updated successfully", data = obj });
        }

       
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var obj = _db.Get(id);
            if (obj == null) return NotFound(new { message = "Category not found" });

            _db.Remove(obj);
            _db.Save();
            return Ok(new { success = true, message = "Category deleted successfully" });
        }
    }
}
