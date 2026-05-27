using Microsoft.AspNetCore.Mvc;
using EventIdeasApi.Models;

namespace EventIdeasApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class IdeasController : ControllerBase
    {
        // רשימה סטטית השומרת את הנתונים בזיכרון לאורך ריצת השרת
        private static readonly List<Idea> _ideas = new List<Idea>();

        // 1. GET: api/ideas
        [HttpGet]
        public ActionResult<IEnumerable<Idea>> GetAll()
        {
            return Ok(_ideas);
        }

        // 2. GET: api/ideas/{id}
        [HttpGet("{id}")]
        public ActionResult<Idea> GetById(long id)
        {
            var idea = _ideas.FirstOrDefault(i => i.Id == id);
            if (idea == null) return NotFound(new { message = "הרעיון לא נמצא" });
            return Ok(idea);
        }

        // 3. POST: api/ideas
        [HttpPost]
        public ActionResult<Idea> Insert([FromBody] Idea newIdea)
        {
            if (_ideas.Any(i => i.Name.Trim().ToLower() == newIdea.Name.Trim().ToLower()))
            {
                return BadRequest(new { message = "שם הרעיון כבר קיים בשרת!" });
            }

            // יצירת מזהה ייחודי מבוסס זמן
            newIdea.Id = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            _ideas.Add(newIdea);

            return CreatedAtAction(nameof(GetById), new { id = newIdea.Id }, newIdea);
        }

        // 4. PUT: api/ideas/{id}
        [HttpPut("{id}")]
        public IActionResult Update(long id, [FromBody] Idea updatedIdea)
        {
            var existingIdea = _ideas.FirstOrDefault(i => i.Id == id);
            if (existingIdea == null) return NotFound(new { message = "הרעיון לא נמצא לעדכון" });

            if (_ideas.Any(i => i.Name.Trim().ToLower() == updatedIdea.Name.Trim().ToLower() && i.Id != id))
            {
                return BadRequest(new { message = "שם הרעיון כבר תפוס על ידי רעיון אחר!" });
            }

            existingIdea.Name = updatedIdea.Name;
            existingIdea.ActivityType = updatedIdea.ActivityType;
            existingIdea.TargetAudience = updatedIdea.TargetAudience;
            existingIdea.Duration = updatedIdea.Duration;
            existingIdea.Status = updatedIdea.Status;

            return NoContent();
        }

        // 5. DELETE: api/ideas/{id}
        [HttpDelete("{id}")]
        public IActionResult Delete(long id)
        {
            var idea = _ideas.FirstOrDefault(i => i.Id == id);
            if (idea == null) return NotFound(new { message = "הרעיון לא נמצא למחיקה" });

            _ideas.Remove(idea);
            return NoContent();
        }
    }
}