using Microsoft.AspNetCore.Mvc;
using LmsMvcApiAssignment2.Models;

namespace LmsMvcApiAssignment2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReaderController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAllReaders()
        {
            return Ok("GET all readers");
        }

        [HttpGet("{id}")]
        public IActionResult GetReaderById(int id)
        {
            return Ok($"GET reader with id {id}");
        }

        [HttpPost]
        public IActionResult CreateReader([FromBody] Reader reader)
        {
            return Ok("POST create reader");
        }

        [HttpPut("{id}")]
        public IActionResult UpdateReader(int id, [FromBody] Reader reader)
        {
            return Ok($"PUT update reader {id}");
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteReader(int id)
        {
            return Ok($"DELETE reader {id}");
        }
    }
}
