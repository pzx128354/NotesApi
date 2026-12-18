using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NotesApi.Data;
using NotesApi.DTOs;
using NotesApi.Models;

namespace NotesApi.Controllers;

[ApiController]
[Route("notes")]
[Authorize]
public class NotesController(NotesDbContext db) : ControllerBase
{
    private int GetUserId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.Parse(value!);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<NoteDto>>> GetAll()
    {
        var userId = GetUserId();
        var notes = await db.Notes
            .Where(n => n.UserId == userId)
            .Select(n => new NoteDto { Id = n.Id, Content = n.Content })
            .ToListAsync();

        return Ok(notes);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<NoteDto>> GetById(int id)
    {
        var note = await db.Notes.FindAsync(id);
        if (note is null)
        {
            return NotFound();
        }

        if (note.UserId != GetUserId())
        {
            return Forbid();
        }

        return Ok(new NoteDto { Id = note.Id, Content = note.Content });
    }

    [HttpPost]
    public async Task<ActionResult<NoteDto>> Create([FromBody] CreateNoteDto dto)
    {
        var note = new Note
        {
            Content = dto.Content,
            UserId = GetUserId()
        };

        db.Notes.Add(note);
        await db.SaveChangesAsync();

        var result = new NoteDto { Id = note.Id, Content = note.Content };
        return CreatedAtAction(nameof(GetById), new { id = note.Id }, result);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateNoteDto dto)
    {
        if (dto.Id != 0 && dto.Id != id)
        {
            return BadRequest();
        }

        var note = await db.Notes.FindAsync(id);
        if (note is null)
        {
            return NotFound();
        }

        if (note.UserId != GetUserId())
        {
            return Forbid();
        }

        note.Content = dto.Content;
        await db.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var note = await db.Notes.FindAsync(id);
        if (note is null)
        {
            return NotFound();
        }

        if (note.UserId != GetUserId())
        {
            return Forbid();
        }

        db.Notes.Remove(note);
        await db.SaveChangesAsync();

        return NoContent();
    }
}
