using Api_ManyToMany_Task.DTOs.Book;
using Api_ManyToMany_Task.Helpers.Exceptions;
using Api_ManyToMany_Task.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Api_ManyToMany_Task.Controllers.Admin
{
    [Route("api/admin/[controller]/[action]")]
    [ApiController]
    public class BookController : ControllerBase
    {
        private readonly IBookService _bookService;
        public BookController(IBookService bookService)
        {
            _bookService = bookService;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] DTOs.Book.BookCreateDto model)
        {
            try
            {
                await _bookService.CreateAsync(model);
                return CreatedAtAction(nameof(Create), "Created succesfully");
            }
            catch (NotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            try
            {
               await _bookService.DeleteAsync(id);
                return Ok();
            }
            catch (NotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Edit([FromRoute] int id, [FromBody] BookEditDto model)
        {
            try
            {
                await _bookService.EditAsync(id, model);
                return Ok();
            }
            catch (NotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}
