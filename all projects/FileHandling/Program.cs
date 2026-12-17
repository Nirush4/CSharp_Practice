
using System.Data;
using System.Linq;



// Create, Read, Append, and  Delete file

string folderPath = Path.Combine(Directory.GetCurrentDirectory(), "data");
string filePath = Path.Combine(folderPath, "notes.txt");

// Ensure the directory exists before writing to a file inside it
Directory.CreateDirectory(folderPath);

// 1. Create / Overwrite a File (File.WriteAllText)

try
{
    string content = "First line of notes\n";
    File.WriteAllText(filePath, content);
    Console.WriteLine("File created/written successfully.");
}
catch (UnauthorizedAccessException ex)
{
    Console.WriteLine($"Permission denied: {ex.Message}");
}


// 2. Read a File (File.ReadAllText / File.ReadAllLines)

try
{
    if (!File.Exists(filePath))
    {
        Console.WriteLine("File does not exist yet.");
        return;
    }

    string text = File.ReadAllText(filePath);
    Console.WriteLine("File contents:");
    Console.WriteLine(text);
}
catch (UnauthorizedAccessException ex)
{
    Console.WriteLine($"Permission denied reading file: {ex.Message}");
}

// 3. Append to a File (File.AppendAllText)

try
{
    string? parentDir = Path.GetDirectoryName(filePath);
    if (!string.IsNullOrEmpty(parentDir))
    {
        Directory.CreateDirectory(parentDir);
    }
    File.AppendAllText(filePath, "Appended line\n");
    Console.WriteLine("Text appended successfully");
}catch(UnauthorizedAccessException ex)
{
    Console.WriteLine($"Permission denied appending to fle {ex.Message}");
}


// 4. Delete a File (File.Delete)

try
{
    if (File.Exists(filePath))
    {
        File.Delete(filePath);
        Console.WriteLine("File deleted successfully");
    }
    else
    {
        Console.WriteLine("Nothing to delete; file was not found.");
    }
}catch(UnauthorizedAccessException ex)
{
    Console.WriteLine($"Permission denied deleting file: {ex.Message}");
}

// Get some information about the file

const string FilePath = "/Users/nirushanrajamanoharan/Downloads/2026-09-04_arbeidskrav-modul-1_python.pdf";

Console.WriteLine(File.GetCreationTime(FilePath));
Console.WriteLine(File.GetLastAccessTime(FilePath));

try
{
    FileInfo fi = new FileInfo(FilePath);
    Console.WriteLine($"Created:  {fi.CreationTime}");
    Console.WriteLine($"Modified: {fi.LastWriteTime}");
    Console.WriteLine($"Size:     {fi.Length}");
    Console.WriteLine($"Dir:      {fi.Directory}");
    Console.WriteLine($"ReadOnly: {fi.IsReadOnly}");

    DateTime targetDate = new DateTime(2026, 8, 4, 12, 0, 0, DateTimeKind.Local);
    File.SetLastWriteTime(FilePath, targetDate);

    fi.Refresh(); // Refresh cached FileInfo properties after modifying the file
    Console.WriteLine($"New Modified: {fi.LastWriteTime}");
}
catch (Exception e)
{
    Console.WriteLine($"Error: {e.Message}");
}


while(true)
{
    Console.Write("Enter your name: ");
    string? name = Console.ReadLine()?.Trim();

    if (string.IsNullOrWhiteSpace(name))
    {
        Console.WriteLine("Error: Name cannot be empty.");
        continue;
    }

    if (name.Any(char.IsDigit))
    {
        Console.WriteLine("Error: Name cannot contain numbers.");
        continue;
    }

    Console.WriteLine($"Hello {name}");
    break;

}