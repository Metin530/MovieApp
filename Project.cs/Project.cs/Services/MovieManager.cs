using Newtonsoft.Json;
using Project.cs.Models.cs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.cs.Services
{
    public class MovieManager
    {
        private readonly string _filePath = @"C:\Users\METIN\source\repos\Project.cs\Project.cs\Data\movie.json";
        
        private List<Movie> _movies = new List<Movie>();

        public MovieManager()
        {
            if (File.Exists(_filePath))
            {
                string json = File.ReadAllText(_filePath, Encoding.UTF8);
                _movies = JsonConvert.DeserializeObject<List<Movie>>(json) ?? new List<Movie>();
            }
            else
            {
                _movies = new List<Movie>();
            }
        }

        public void AddMovie(Movie movie)
        {
            _movies.Add(movie);
            SaveChanges();
            Console.WriteLine($"Film elave olundu: {movie.Title}");

        }

        public void ShowAllMovies()
        {
            if (_movies.Count == 0)
            {
                Console.WriteLine("Hal-hazırda heç bir film yoxdur.");
                return;
            }

            Console.WriteLine("\n--- Filmlər" +
                "  ---");

            bool filmTapildi = false;

            foreach (Movie movie in _movies)
            {
                if (movie.Year < 2025)
                {
                    movie.DisplayInfo();
                    Console.WriteLine("---------ooo-----------");
                    filmTapildi = true;
                }
            }

            if (!filmTapildi)
            {
                Console.WriteLine("2025-ci ilden aşağı film tapılmadı.");
            }
        }

        private void SaveChanges()
        {
            string directory = Path.GetDirectoryName(_filePath);
            if (!Directory.Exists(directory))
                Directory.CreateDirectory(directory);

            string json = JsonConvert.SerializeObject(_movies, Formatting.Indented);
            File.WriteAllText(_filePath, json, Encoding.UTF8);
        }





    }
}
