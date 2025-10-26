namespace ConsoleApp1
{
    internal class Theater : Base
    {
        public int IdCount = 1;
        public Movie[] movies = new Movie[0];
        public Theater(string name)

        {
            Name = name;
            Id = IdCount++;
        }

        public int Length { get; internal set; }

        public void AddMovie(Movie movie)
        {
            foreach (var item in movies)
            {
                if (item.Id == movie.Id)
                {
                    Console.WriteLine("Bu film artiq movcuddur.");
                    return;
                }
            }
            Movie[] newMovie = new Movie[movies.Length + 1];
            for (int i = 0; i < movies.Length; i++)
            {
                newMovie[i] = movies[i];
            }
            newMovie[newMovie.Length - 1] = movie;
            movies = newMovie;
            Console.WriteLine("Repertuara film elave olundu.");
        }
        public void ListAllMovies()
        {
            if (movies.Length == 0)
            {
                Console.WriteLine("Repertuarda film yoxdur.");
                return;
            }
            foreach (var item in movies)
            {
                Console.WriteLine($"Id: {item.Id}, Name: {item.Name}, Director: {item.Director}, Genre: {item.Genre.Name}, Age Limit: {item.AgeLimit}+");
            }
        }
        public void RemoveMovie(Movie movie)
        {
            int index = 0;
            for (int i = 0; i < movies.Length; i++)
            {
                if (movies[i].Id == movie.Id)
                {
                    index = i;
                    break;
                }
            }
            Movie[] newMovie = new Movie[movies.Length - 1];
            for (int i = 0, j = 0; i < movies.Length; i++)
            {
                if (i == index)
                    continue;
                newMovie[j] = movies[i];
                j++;
            }
            movies = newMovie;
            Console.WriteLine("Repertuardan film silindi.");
        }
    }
}
