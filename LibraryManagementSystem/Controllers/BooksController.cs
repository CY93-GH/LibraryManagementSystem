using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly LibraryDbContext _context;

    public BooksController(LibraryDbContext context)
    {
        _context = context;
    }

   [HttpGet]
public async Task<IActionResult> Get(int pageNumber = 1, int pageSize = 10)
{
    var query = _context.Books.AsQueryable();

    var totalRecords = await query.CountAsync();

    var books = await query
        .Skip((pageNumber - 1) * pageSize)
        .Take(pageSize)
        .ToListAsync();

    var result = new PagedResult<Book>
    {
        PageNumber = pageNumber,
        PageSize = pageSize,
        TotalRecords = totalRecords,
        Data = books
    };

    return Ok(result);
}

[Authorize(Roles = "Admin,Librarian")]
[HttpPost]
public async Task<IActionResult> Create(Book book)
    [HttpPost]
    public async Task<IActionResult> Create(Book book)
    {
        book.AvailableCopies = book.TotalCopies;
        _context.Books.Add(book);
        await _context.SaveChangesAsync();
        return Ok(book);
    }
}