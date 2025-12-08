using CourseWork.Models;
using Microsoft.AspNetCore.Mvc;
using CourseWork.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using CourseWork.Dtos;
using Microsoft.AspNetCore.Identity;

namespace CourseWork.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class PostController : ControllerBase
{
    private readonly CourseWorkDb _context;
    private readonly UserManager<User> _userManager;

    public PostController(UserManager<User> userManager, CourseWorkDb context)
    {
        _context = context;
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<GetPostDto>>> GetAll()
    {
        var posts = await _context.Posts
            .Include(p => p.Author)
            .ToListAsync();

        var result = posts.Select(post => new GetPostDto
        {
            Title = post.Title,
            Text = post.Text,
            Author = post.Author?.DisplayName ?? "Unknown",
            PubDate = post.PubDate
        }).ToList();

        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetPost(int id)
    {
        var post = await _context.Posts
            .Include(p => p.Author)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (post == null) return NotFound();

        var postDto = new GetPostDto
        {
            Title = post.Title,
            Text = post.Text,
            Author = post.Author?.DisplayName ?? "Unknown",
            PubDate = post.PubDate
        };

        return Ok(postDto);
    }

    [Authorize]
    [HttpPost]
    public async Task<ActionResult<Post>> Create(CreatePostDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null) return Unauthorized();

        var post = new Post
        {
            Title = dto.Title,
            Text = dto.Text,
            AuthorId = userId,
            PubDate = DateTime.UtcNow
        };

        _context.Posts.Add(post);
        await _context.SaveChangesAsync();

        // подтягиваем автора сразу (можно через _userManager или Include)
        var user = await _userManager.FindByIdAsync(userId);

        var postDto = new GetPostDto
        {
            Title = post.Title,
            Text = post.Text,
            Author = user?.DisplayName ?? "Unknown",
            PubDate = post.PubDate
        };

        return Ok(postDto);
    }

    [Authorize]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var post = await _context.Posts.FindAsync(id);
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (post == null)
            return NotFound();
        if (post.AuthorId != userId)
            return Forbid();
        _context.Posts.Remove(post);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [Authorize]
    [HttpPatch("{id}")]
    public async Task<IActionResult> UpdatePost(int id, UpdatePostDto dto)
    {
        var post = await _context.Posts
            .Include(p => p.Author)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (post == null)
            return NotFound();

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (post.AuthorId != userId)
            return Forbid(); // только автор может редактировать

        // обновляем только те поля, которые пришли
        if (!string.IsNullOrWhiteSpace(dto.Title))
            post.Title = dto.Title;

        if (!string.IsNullOrWhiteSpace(dto.Text))
            post.Text = dto.Text;

        await _context.SaveChangesAsync();

        // возвращаем обновлённый пост через DTO
        var postDto = new GetPostDto
        {
            Title = post.Title,
            Text = post.Text,
            Author = post.Author?.DisplayName ?? "Unknown",
            PubDate = post.PubDate
        };

        return Ok(postDto);
    }

}