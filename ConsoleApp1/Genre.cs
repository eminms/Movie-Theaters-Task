
namespace ConsoleApp1
{
    internal class Genre : Base
    {
        public int IdCount = 1;
        public Genre(string name)
        {
            Name = name;
            Id = IdCount++;
        }
    }
}
