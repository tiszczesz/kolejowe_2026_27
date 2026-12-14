using System;

namespace cw12_files.Models;

public class FileRepoBooks : IRepoBooks
{
    private string filename;
    public List<Book> Books;
    public FileRepoBooks(string filename = "books.json")
    {
        this.filename = filename;
        LoadFromFile(filename);
    }

    private void LoadFromFile(string filename)
    {
        if (File.Exists(filename))
        {
            string json = File.ReadAllText(filename);
            Books = System.Text.Json.JsonSerializer
                 .Deserialize<List<Book>>(json) ?? new List<Book>();
        }
        else
        {
            Books = new List<Book>();
        }
    }

    public void DeleteBook(Book book)
    {
        throw new NotImplementedException();
    }

    public List<Book> GetAll()
    {
        return Books ?? new List<Book>();
    }

    public Book? GetById(int id)
    {
        throw new NotImplementedException();
    }

    public void InsertBook(Book book)
    {
        Books.Add(book);
        SaveToFile();
    }

    private void SaveToFile()
    {
        string jsonBooks = System.Text.Json.JsonSerializer
        .Serialize(Books, new System.Text.Json.JsonSerializerOptions
        {
            WriteIndented = true
        });
        File.WriteAllText(filename,jsonBooks);
    }

    public void UpdateBook(Book book)
    {
        throw new NotImplementedException();
    }
    public int GetLastRepo()
    {
        return (Books != null && Books.Count > 0) ?
        Books.Max((b) => b.Id) : 0;

    }
}
