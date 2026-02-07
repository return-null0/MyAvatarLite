using System;
using System.Collections.Generic;
using System.Linq;
using MyAvatarLite;
using System.Threading.Tasks;

// Top-level statements (no need for public static void Main in C# 9+)
var patients = new List<Patient>
{
    new(1, "John", "Doe", new DateTime(1980, 1, 1)),
    new(2, "Jane", "Smith", new DateTime(1995, 5, 20)),
    new(3, "Sam", "Brown", new DateTime(2000, 12, 1))
};

// TASK: Find all patients born after 1990 and order by Last Name.

var youngPatients = patients
    .Where(p => p.DateOfBirth.Year > 1990)
    .OrderBy(p => p.LastName)
    .ToList();

foreach (var p in youngPatients)
{
    // String interpolation using '$' is standard in C#
    Console.WriteLine($"Found Patient: {p.LastName}, {p.FirstName}");
}


// an async method - like js
// "Task<T>" is the return type, similar to Promise
async Task<List<ClinicalNote>> FetchNotesAsync(int patientId)
{
    Console.WriteLine($"Fetching notes for Patient {patientId}...");
    
    await Task.Delay(1000); // Simulate DB latency
    
    return new List<ClinicalNote>
    {
        new ClinicalNote { NoteId = 101, Content = "Patient reported mild fever." },
        new ClinicalNote { NoteId = 102, Content = "Prescribed rest." }
    };
}


Console.WriteLine("Starting data fetch...");
var notes = await FetchNotesAsync(1); 
//Console.Write(FetchNotesAsync(1));
Console.WriteLine($"Fetched {notes.Count} notes.");