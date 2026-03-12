namespace Projet_1
{
    public class Movie
    {
        public string Title { get; set; }
        public int Duration { get; set; } // duration in minutes

        public void Display()
        {
            Console.WriteLine($"Title: {Title}");
            Console.WriteLine($"Duration: {Duration} minutes");
        }
    }
}