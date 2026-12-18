using System.ComponentModel.DataAnnotations;

namespace NotesApi.DTOs;

public class NoteDto
{
    public int Id { get; set; }
    public string Content { get; set; } = string.Empty;
}

public class CreateNoteDto
{
    [Required]
    public string Content { get; set; } = string.Empty;
}

public class UpdateNoteDto
{
    public int Id { get; set; }

    [Required]
    public string Content { get; set; } = string.Empty;
}
