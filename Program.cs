namespace Projet_1;

class Program
{
    static void Main(string[] args)
    {
        // Exercise 1: create a Movie instance, assign title and duration, display info
        var film = new Movie();
        film.Title = "Inception";
        film.Duration = 148;
        film.Display();
    }
}
