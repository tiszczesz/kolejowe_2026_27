using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace cw12_files.Models;

public class Book
{
    public int Id { get; set; }

    [DisplayName("Tytuł książki")]
    [Required(ErrorMessage = "Musisz podać tytuł")]
    public string Title { get; set; }

    [DisplayName("Autor książki")]
    [Required(ErrorMessage = "Musisz podać autora")]
    public string Author { get; set; }

    [DisplayName("Cena książki")]
    [Required(ErrorMessage = "Musisz podać cenę")]
    public decimal? Price { get; set; }
}
