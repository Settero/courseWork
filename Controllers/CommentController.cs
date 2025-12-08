using CourseWork.Models;
using CourseWork.Dtos;
using CourseWork.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace CourseWork.Controllers;

[ApiController]
[Route("api/v1/post/{postId}/[controller]")]
public class CommentController : ControllerBase
{
    private readonly CourseWorkDb _context;
    private readonly UserManager<User> _userManager;

    public CommentController(CourseWorkDb context, UserManager<User> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<GetCommentDto>>> GetAll(int postId)
    {
        var comments = await _context.Comments
            .Where(c => c.PostId == postId)
            .Include(c => c.Author)
            .ToListAsync();

        if (!comments.Any()) return NotFound();

        var result = comments.Select(c => new GetCommentDto
        {
            Text = c.Text,
            Author = c.Author?.DisplayName ?? "Unknown",
            PubDate = c.PubDate
        }).ToList();

        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<GetCommentDto>> GetComment(int postId, int id)
    {
        var comment = await _context.Comments
            .Where(c => c.PostId == postId && c.Id == id)
            .Include(c => c.Author)
            .FirstOrDefaultAsync();

        if (comment == null) return NotFound();

        var commentDto = new GetCommentDto
        {
            Text = comment.Text,
            Author = comment.Author?.DisplayName ?? "Unknown",
            PubDate = comment.PubDate
        };

        return Ok(commentDto);
    }

    [Authorize]
    [HttpPost]
    public async Task<ActionResult<GetCommentDto>> Create(int postId, CreateCommentDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null) return Unauthorized();

        var comment = new Comment
        {
            Text = dto.Text,
            PostId = postId,
            AuthorId = userId,
            PubDate = DateTime.UtcNow
        };

        _context.Comments.Add(comment);
        await _context.SaveChangesAsync();

        var user = await _userManager.FindByIdAsync(userId);

        var commentDto = new GetCommentDto
        {
            Text = comment.Text,
            Author = user?.DisplayName ?? "Unknown",
            PubDate = comment.PubDate
        };

        return Ok(commentDto);
    }

    [Authorize]
    [HttpPatch("{id}")]
    public async Task<ActionResult<GetCommentDto>> Update(int postId, int id, UpdateCommentDto dto)
    {
        var comment = await _context.Comments
            .Where(c => c.PostId == postId && c.Id == id)
            .Include(c => c.Author)
            .FirstOrDefaultAsync();

        if (comment == null) return NotFound();

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (comment.AuthorId != userId) return Forbid();

        comment.Text = dto.Text;

        await _context.SaveChangesAsync();

        var commentDto = new GetCommentDto
        {
            Text = comment.Text,
            Author = comment.Author?.DisplayName ?? "Unknown",
            PubDate = comment.PubDate
        };

        return Ok(commentDto);
    }

    [Authorize]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int postId, int id)
    {
        var comment = await _context.Comments
            .Where(c => c.PostId == postId && c.Id == id)
            .FirstOrDefaultAsync();

        if (comment == null) return NotFound();

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (comment.AuthorId != userId) return Forbid();

        _context.Comments.Remove(comment);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
