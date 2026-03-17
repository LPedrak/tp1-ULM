namespace Projet_1;

class Program
{
    static void Main(string[] args)
    {
        Movie film = new Movie();
        film.SetTitle("Inception");
        film.SetDuration(148);
        film.Display();
    }
}
