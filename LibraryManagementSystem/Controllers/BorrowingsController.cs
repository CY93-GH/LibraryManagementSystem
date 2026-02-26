using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BorrowingsController : ControllerBase
{
    private readonly LibraryDbContext _context;

    public BorrowingsController(LibraryDbContext context)
    {
        _context = context;
    }

[Authorize(Roles = "Member")]
    [HttpPost("borrow")]
    public async Task<IActionResult> Borrow(int bookId, int memberId)
    {
        var book = await _context.Books.FindAsync(bookId);

        if (book == null || book.AvailableCopies <= 0)
            return BadRequest("Book not available");

        book.AvailableCopies--;

        var borrowing = new Borrowing
        {
            BookId = bookId,
            MemberId = memberId,
            DueDate = DateTime.UtcNow.AddDays(14)
        };

        _context.Borrowings.Add(borrowing);
        await _context.SaveChangesAsync();

        return Ok(borrowing);
    }

    [HttpPost("return/{id}")]
    public async Task<IActionResult> Return(int id)
    {
        var borrowing = await _context.Borrowings
            .Include(b => b.Book)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (borrowing == null || borrowing.ReturnDate != null)
            return BadRequest("Invalid return");

        borrowing.ReturnDate = DateTime.UtcNow;
        borrowing.Book!.AvailableCopies++;

        await _context.SaveChangesAsync();
        return Ok(borrowing);
    }
}