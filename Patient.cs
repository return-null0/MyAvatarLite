using System;

namespace MyAvatarLite
{
    public record Patient(int Id, string FirstName, string LastName, DateTime DateOfBirth);

    public class ClinicalNote
    {
        public int NoteId { get; set; }
        public string Content { get; set; } = string.Empty; // Default value to avoid nulls
        public DateTime CreatedAt { get; init; } = DateTime.Now;
    }
}