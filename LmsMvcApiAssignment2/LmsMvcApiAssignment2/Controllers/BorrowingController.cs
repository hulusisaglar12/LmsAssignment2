using Microsoft.AspNetCore.Mvc;
using LmsMvcApiAssignment2.Models;

namespace LmsMvcApiAssignment2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BorrowingController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAllBorrowings()
        {
            return Ok("GET all borrowings");
        }

        [HttpGet("{id}")]
        public IActionResult GetBorrowingById(int id)
        {
            return Ok($"GET borrowing with id {id}");
        }

        [HttpPost]
        public IActionResult CreateBorrowing([FromBody] Borrowing borrowing)
        {
            return Ok("POST create borrowing");
        }

        [HttpPut("{id}")]
        public IActionResult UpdateBorrowing(int id, [FromBody] Borrowing borrowing)
        {
            return Ok($"PUT update borrowing {id}");
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteBorrowing(int id)
        {
            return Ok($"DELETE borrowing {id}");
        }
    }
}
