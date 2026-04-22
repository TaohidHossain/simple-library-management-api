using Microsoft.AspNetCore.Mvc;
using LibraryManagementApi.Data;
using LibraryManagementApi.DTOs;
using LibraryManagementApi.Models;

namespace LibraryManagementApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly AppDbContext _context;

    public BooksController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<ActionResult<BookResponseDto>> CreateBook(BookCreateDto createDto)
    {
        var book = new Book
        {
            Title = createDto.Title,
            Author = createDto.Author,
            ISBN = createDto.ISBN,
            AvailableCopies = createDto.AvailableCopies
        };

        _context.Books.Add(book);
        await _context.SaveChangesAsync();

        var response = new BookResponseDto
        {
            Id = book.Id,
            Title = book.Title,
            Author = book.Author,
            ISBN = book.ISBN,
            AvailableCopies = book.AvailableCopies
        };

        return CreatedAtAction(nameof(CreateBook), new { id = book.Id }, response);
    }
}