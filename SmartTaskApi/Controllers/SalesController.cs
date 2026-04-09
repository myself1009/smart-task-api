using Microsoft.AspNetCore.Mvc;
using SmartTaskApi.Data;
using SmartTaskApi.Models;

namespace SmartTaskApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SalesController : ControllerBase
    {
        private readonly BookSalesRepository _repo;

        public SalesController(BookSalesRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var sales = await _repo.GetAllAsync();
            return Ok(sales);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var sale = await _repo.GetByIdAsync(id);
            if (sale == null) return NotFound();
            return Ok(sale);
        }

        [HttpGet("book/{bookId}")]
        public async Task<IActionResult> GetByBookId(int bookId)
        {
            var sales = await _repo.GetByBookIdAsync(bookId);
            return Ok(sales);
        }

        [HttpPost]
        public async Task<IActionResult> CreateSale([FromBody] BookSales sale)
        {
            var created = await _repo.AddAsync(sale);
            if (created == null) 
                return BadRequest("Book not found or insufficient stock quantity.");
            
            return CreatedAtAction(nameof(GetById), new { id = created.SaleID }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] BookSales sale)
        {
            var updated = await _repo.UpdateAsync(id, sale);
            if (updated == null) return NotFound();
            return Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _repo.DeleteAsync(id);
            if (!deleted) return NotFound();
            return NoContent();
        }
    }
}
