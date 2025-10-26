namespace ConsoleApp1
{
    internal class Movie : Base
    {
        public string Director { get; set; }
        public Genre Genre { get; set; }
        public int AgeLimit { get; set; }
        public int IdCount = 1;
        public Movie(string name,string director, Genre genre, int ageLimit)     
        {
            int IdCount = 1;
            Director = director;
            Genre = genre;
            AgeLimit = ageLimit;
            Id = IdCount++;
            if (ageLimit == 13 || ageLimit == 16 || ageLimit == 18)
            {
                AgeLimit = ageLimit;
            }
            else
            {
                Console.WriteLine("Yasin catmir,min 13 olmalidir.");
                AgeLimit = 13;
            }
        }

    }
}
