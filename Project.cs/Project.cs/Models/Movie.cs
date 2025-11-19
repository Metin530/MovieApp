using Project.cs.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project.cs;
 
namespace Project.cs.Models.cs
{
    public class Movie : Media , IPlayable
    {
        public Genre Genre { get; set; }
        public bool Watched { get; private set; }

       
        public Movie(string title, int year, Genre genre)
        {
            Title = title;
            Year = year;
            Genre = genre;
            Watched = false;
        }

        
        public void MarkAsWatched()
        {
            Watched = true;
            Console.WriteLine($"{Title} izlənilmiş kimi qeyd olundu.");
        }

        
        public void MarkAsUnwatched()
        {
            Watched = false;
            Console.WriteLine($"{Title} izlənilməmiş kimi qeyd olundu.");
        }

        
        public override void DisplayInfo()
        {
            Console.WriteLine($"Ad: {Title}");
            Console.WriteLine($"İl: {Year}");
            Console.WriteLine($"Janr: {Genre}");
            Console.WriteLine($"Status: {(Watched ? "İzlənilib" : "İzlənilməyib")}");
        }

        
        public void Play()
        {
            Console.WriteLine($"Playing {Title}...");
        }

        public void Stop()
        {
            Console.WriteLine($"{Title} stopped.");
        }



    }
}
