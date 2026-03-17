using System.Dynamic;

namespace Projet_1
{
    public class Movie
    {
        private string title;

        private int duration;
        public string GetTitle() 
        { return title ;
        }
        public void SetTitle(string title)
        {
            this.title=title;
        }
        public int GetDuration() 
        { return duration;
        }
                public void SetDuration(int duration)
        {
            this.duration=duration;
        }

        public void Display()
        {
            Console.WriteLine($"Title: {title}");
            Console.WriteLine($"Duration: {duration} minutes");
        }
    }
}