using System;

namespace cw12_files.Models;

public interface IRepoBooks
{
    public List<Book> GetAll();
    public Book? GetById(int id);
    public void InsertBook(Book book);
    public void DeleteBook(Book book);
    public void UpdateBook(Book book);
}
