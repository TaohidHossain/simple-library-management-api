using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryManagementApi.Data;
using LibraryManagementApi.DTOs;
using LibraryManagementApi.Models;

namespace LibraryManagementApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LoansController : ControllerBase
{
    private readonly AppDbContext _context;

    public LoansController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<ActionResult<LoanResponseDto>> CreateLoan(LoanCreateDto createDto)
    {
        var book = await _context.Books.FindAsync(createDto.BookId);
        if (book is null)
            return BadRequest("Book not found");

        if (book.AvailableCopies <= 0)
            return StatusCode(400, "No copies available");

        var member = await _context.Members.FindAsync(createDto.MemberId);
        if (member is null)
            return BadRequest("Member not found");

        book.AvailableCopies--;

        var loan = new Loan
        {
            BookId = createDto.BookId,
            MemberId = createDto.MemberId,
            BorrowedAt = DateTime.UtcNow,
            DueDate = createDto.DueDate
        };

        _context.Loans.Add(loan);
        await _context.SaveChangesAsync();

        var response = new LoanResponseDto
        {
            Id = loan.Id,
            BookId = loan.BookId,
            BookTitle = book.Title,
            MemberId = loan.MemberId,
            MemberName = member.FullName,
            BorrowedAt = loan.BorrowedAt,
            DueDate = loan.DueDate
        };

        return CreatedAtAction(nameof(CreateLoan), new { id = loan.Id }, response);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<LoanResponseDto>>> GetLoans()
    {
        var loans = await _context.Loans
            .Include(l => l.Book)
            .Include(l => l.Member)
            .Select(l => new LoanResponseDto
            {
                Id = l.Id,
                BookId = l.BookId,
                BookTitle = l.Book!.Title,
                MemberId = l.MemberId,
                MemberName = l.Member!.FullName,
                BorrowedAt = l.BorrowedAt,
                DueDate = l.DueDate
            })
            .ToListAsync();

        return Ok(loans);
    }
}