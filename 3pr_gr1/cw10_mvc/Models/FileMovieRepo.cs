using System;

namespace cw10_mvc.Models;

public class FileMovieRepo
{
    private string filename;
    public List<Movie> Movies { get; set; }
    public FileMovieRepo(string filename = "movies.json")
    {
        this.filename = filename;
        Movies = LoadFromFile();
    }
    private List<Movie> LoadFromFile()
    {
        if (!File.Exists(filename))
        {
            return new List<Movie>();
        }
        string json = File.ReadAllText(filename);
        return System.Text.Json.JsonSerializer
        .Deserialize<List<Movie>>(json) ?? new List<Movie>();
    }

}
