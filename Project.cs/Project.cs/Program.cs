using Project.cs.Models.cs;
using Project.cs.Services;

namespace Project.cs
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            {
                MovieManager manager = new MovieManager();

                while (true)
                {
                    Console.WriteLine("\n===== Film Kolleksiya Sistemi =====");
                    Console.WriteLine("1. Film əlavə et");
                    Console.WriteLine("2. Bütün filmləri göstər");
                    Console.WriteLine("3. Çıxış");
                    Console.Write("Seçim edin: ");
                    string choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "1":
                            AddMovieMenu(manager);
                            break;

                        case "2":
                            manager.ShowAllMovies();
                            break;

                        case "3":
                            Console.WriteLine("Proqram bitir...");
                            return;

                        default:
                            Console.WriteLine("Yanlış seçim etdiniz!");
                            break;
                    }
                }
            }

            static void AddMovieMenu(MovieManager manager)
            {
                Console.Write("Filmin adı: ");
                string title = Console.ReadLine();

                Console.Write("İl: ");
                int year;
                while (!int.TryParse(Console.ReadLine(), out year) || year < 0 && year < 2025 )
                {
                    Console.Write("Zehmet olmasa düzgün il daxil edin(Menfi və  2025 ci ilden böyük ola bilməz): ");
                }

                Console.WriteLine("Janr seçin:");
                Console.WriteLine("1. Action");
                Console.WriteLine("2. Comedy");
                Console.WriteLine("3. Drama");
                Console.WriteLine("4. Horror");
                Console.WriteLine("5. SciFi");
                Console.WriteLine("6. Romance");
                Console.WriteLine("7. Documentary");
                Console.Write("Seçim: ");
                int genreChoice;
                int.TryParse(Console.ReadLine(), out genreChoice);
                Genre selectedGenre = (Genre)(genreChoice - 1);

                Movie movie = new Movie(title, year, selectedGenre);
                manager.AddMovie(movie);
            }
        }
    }
}
