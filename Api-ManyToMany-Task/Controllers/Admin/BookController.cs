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
    }
}
