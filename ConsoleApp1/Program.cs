namespace ConsoleApp1
{
    internal class Program
    {
        static Theater[] theaters = new Theater[0];
        static Genre[] genres = new Genre[0];
        static Movie[] movies = new Movie[0];
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("1. Yeni teatr yarat");
                Console.WriteLine("2. Yeni janr yarat");
                Console.WriteLine("3. Yeni film yarat");
                Console.WriteLine("4. Teatra daxil ol");
                Console.WriteLine("5. Exit");

                Console.Write("Sec:");
                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        CreateTheather();
                        break;
                    case "2":
                        CreateGenre();
                        break;
                    case "3":
                        CreateMovie();
                        break;
                    case "4":
                        EnterTheater();
                        break;
                    case "5":
                        Console.WriteLine("Exit.");
                        return;
                    default:
                        Console.WriteLine("Yanlis secim.");
                        break;
                }
            }
        }
        static void CreateTheather()
        {
            Console.Write("Teatrin adini daxil edin: ");
            string name = Console.ReadLine();
            Theater newTheater = new Theater(name);
            Array.Resize(ref theaters, theaters.Length + 1);
            theaters[theaters.Length - 1] = newTheater;
            Console.WriteLine($"Teatr yaradildi. Id: {newTheater.Id}, Ad: {newTheater.Name}");

        }
        static void CreateGenre()
        {
            Console.Write("Janrin adini daxil edin: ");
            string name = Console.ReadLine();
            Genre newGenre = new Genre(name);
            Array.Resize(ref genres, genres.Length + 1);
            genres[genres.Length - 1] = newGenre;
            Console.WriteLine($"Janr yaradildi. Id: {newGenre.Id}, Ad: {newGenre.Name}");
        }
        static void CreateMovie()
        {
            if (genres.Length == 0)
            {
                Console.WriteLine("Janr yoxdur.");
                return;
            }
            Console.Write("Filmin adini daxil edin: ");
            string name = Console.ReadLine();
            Console.Write("Rejissorun adini daxil edin: ");
            string director = Console.ReadLine();
            Console.WriteLine("Janrlar:");
            for (int i = 0; i < genres.Length; i++)
            {
                Console.WriteLine($"{genres[i].Id}. {genres[i].Name}");
            }
            Console.Write("Janrin Id-sini daxil edin: ");
            int genreId = int.Parse(Console.ReadLine());
            Genre selectedGenre = null;
            foreach (var items in genres)
            {
                if (items.Id == genreId)
                {
                    selectedGenre = items;
                    break;
                }
            }
            if (selectedGenre == null)
            {
                Console.WriteLine("Yanlis janr Id'si.");
                return;
            }
            Console.Write("Yas limitini daxil edin (13,16,18): ");
            int ageLimit = int.Parse(Console.ReadLine());
            Movie newMovie = new Movie(name, director, selectedGenre, ageLimit);
            Array.Resize(ref movies, movies.Length + 1);
            movies[movies.Length - 1] = newMovie;
            Console.WriteLine($"Film yaradildi. Id: {newMovie.Id}, Ad: {newMovie.Name}, Rejissor: {newMovie.Director}, Janr: {newMovie.Genre.Name}, Yas limiti: {newMovie.AgeLimit}+");
        }
        static void EnterTheater()
        {
            if (theaters.Length == 0)
            {
                Console.WriteLine("Teatr yoxdur.");
                return;
            }
            Console.WriteLine("Teatrlar:");
            for (int i = 0; i < theaters.Length; i++)
            {
                Console.WriteLine($"{theaters[i].Id}. {theaters[i].Name}");
            }
            Console.Write("Teatrin Id-sini daxil edin: ");
            int theaterId = int.Parse(Console.ReadLine());
            Theater selectedTheater = null;
            foreach (var items in theaters)
            {
                if (items.Id == theaterId)
                {
                    selectedTheater = items;
                    break;
                }
            }
            if (selectedTheater == null)
            {
                Console.WriteLine("Yanlis teatr Id'si.");
                return;
            }
            TheaterMenu(selectedTheater);
        }
        static void TheaterMenu(Theater theater)
        {
            while (true)
            {
                Console.WriteLine($"Teatr: {theater.Name}");
                Console.WriteLine("1. Film elave et");
                Console.WriteLine("2. Butun filmleri goster");
                Console.WriteLine("3. Film sil");
                Console.WriteLine("4. Cixis");
                Console.Write("Sec:");
                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        if (movies.Length == 0)
                        {
                            Console.WriteLine("Film yoxdur.");
                            break;
                        }
                        Console.WriteLine("Filmler:");
                        for (int i = 0; i < movies.Length; i++)
                        {
                            Console.WriteLine($"{movies[i].Id}. {movies[i].Name}");
                        }
                        Console.Write("Filmin Id-sini daxil edin: ");
                        int movieId = int.Parse(Console.ReadLine());
                        Movie selectedMovie = null;
                        foreach (var items in movies)
                        {
                            if (items.Id == movieId)
                            {
                                selectedMovie = items;
                                break;
                            }
                        }
                        if (selectedMovie == null)
                        {
                            Console.WriteLine("Yanlis film Id'si.");
                            break;
                        }
                        theater.AddMovie(selectedMovie);
                        break;
                    case "2":
                        theater.ListAllMovies();
                        break;
                    case "3":
                        if (theater.movies.Length == 0)
                        {
                            Console.WriteLine("Repertuarda film yoxdur.");
                            break;
                        }
                        Console.WriteLine("Filmler:");
                        for (int i = 0; i < theater.movies.Length; i++)
                        {
                            Console.WriteLine($"{theater.movies[i].Id}. {theater.movies[i].Name}");
                        }
                        Console.Write("Silmek istediyiniz filmin Id-sini daxil edin: ");
                        int removeMovieId = int.Parse(Console.ReadLine());
                        Movie movieToRemove = null;
                        foreach (var items in theater.movies)
                        {
                            if (items.Id == removeMovieId)
                            {
                                movieToRemove = items;
                                break;
                            }
                        }
                        if (movieToRemove == null)
                        {
                            Console.WriteLine("Yanlis film Id'si.");
                            break;
                        }
                        theater.RemoveMovie(movieToRemove);
                        break;
                    case "4":
                        Console.WriteLine("Exit.");
                        return;
                    default:
                        Console.WriteLine("Yanlis secim.");
                        break;
                }
            }
        }
    }
}
