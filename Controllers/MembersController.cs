using Microsoft.AspNetCore.Mvc;
using LibraryManagementApi.Data;
using LibraryManagementApi.DTOs;
using LibraryManagementApi.Models;

namespace LibraryManagementApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MembersController : ControllerBase
{
    private readonly AppDbContext _context;

    public MembersController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<ActionResult<MemberResponseDto>> CreateMember(MemberCreateDto createDto)
    {
        var member = new Member
        {
            FullName = createDto.FullName,
            Email = createDto.Email,
            IsActive = true
        };

        _context.Members.Add(member);
        await _context.SaveChangesAsync();

        var response = new MemberResponseDto
        {
            Id = member.Id,
            FullName = member.FullName,
            Email = member.Email,
            IsActive = member.IsActive
        };

        return CreatedAtAction(nameof(CreateMember), new { id = member.Id }, response);
    }
}