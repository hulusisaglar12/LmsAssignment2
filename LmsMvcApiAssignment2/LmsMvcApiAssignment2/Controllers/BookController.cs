using Microsoft.AspNetCore.Mvc;
using LmsMvcApiAssignment2.Models;

namespace LmsMvcApiAssignment2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAllBooks()
        {
            return Ok("GET all books");
        }

        [HttpGet("{id}")]
        public IActionResult GetBookById(int id)
        {
            return Ok($"GET book with id {id}");
        }

        [HttpPost]
        public IActionResult CreateBook([FromBody] Book book)
        {
            return Ok("POST create book");
        }

        [HttpPut("{id}")]
        public IActionResult UpdateBook(int id, [FromBody] Book book)
        {
            return Ok($"PUT update book {id}");
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteBook(int id)
        {
            return Ok($"DELETE book {id}");
        }
    }
}
