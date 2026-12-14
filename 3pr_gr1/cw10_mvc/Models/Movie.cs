using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace cw10_mvc.Models;

public class Movie
{

    public int Id { get; set; }

    [DisplayName("Podaj tytuł")]
    [Required(ErrorMessage = "Musisz podać tuytuł")]
    public string Title { get; set; }

    [DisplayName("Podaj reżysera")]
    [Required(ErrorMessage = "Musisz podać reżysera")]
    public string Director { get; set; }

    [DisplayName("Podaj Rok")]
    [Required(ErrorMessage = "Musisz podać Rok")]
    public int? Year { get; set; }
}
