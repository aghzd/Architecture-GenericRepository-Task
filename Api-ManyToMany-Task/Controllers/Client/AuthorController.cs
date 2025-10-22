using Api_ManyToMany_Task.Helpers.Exceptions;
using Api_ManyToMany_Task.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Api_ManyToMany_Task.Controllers.Client
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class AuthorController : ControllerBase
    {
        private readonly IAuthorService _authorService;
        public AuthorController(IAuthorService authorService)
        {
            _authorService = authorService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var authors = await _authorService.GetAllAsync();
            return Ok(authors);
        }
        [HttpGet]
        public async Task<IActionResult> GetById([FromQuery] int id)
        {
            try
            {
                var author = await _authorService.GetByIdAsync(id);
                return Ok(author);
            }
            catch(NotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }
        [HttpGet]
        public async Task<IActionResult> Search([FromQuery] string name)
        {
            var authors = await _authorService.SearchByNameAsync(name);
            return Ok(authors);
        }
    }
}
