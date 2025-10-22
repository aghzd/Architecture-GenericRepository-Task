using Api_ManyToMany_Task.Helpers.Exceptions;
using Api_ManyToMany_Task.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Formats.Asn1;

namespace Api_ManyToMany_Task.Controllers.Client
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class BookController : ControllerBase
    {
        private readonly IBookService _bookService;
        public BookController(IBookService bookService)
        {
            _bookService = bookService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var books = await _bookService.GetAllAsync();
            return Ok(books);
        }
        [HttpGet]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var book = await _bookService.GetById(id);
                return Ok(book);
            }
            catch (NotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }
        [HttpGet]
        public async Task<IActionResult> Search([FromQuery] string name)
        {
            var books = await _bookService.SearchByNameAsync(name);
            return Ok(books);
        }
        [HttpGet]
        public async Task<IActionResult> Filter([FromQuery] string color)
        {
            var books = await _bookService.FilterByColorAsync(color);
            return Ok(books);
        }
        [HttpGet]
        public async Task<IActionResult> FilterByAuthor([FromQuery] string author)
        {
            var books = await _bookService.FilterByAuthorAsync(author);
            return Ok(books);
        }
    }
}
