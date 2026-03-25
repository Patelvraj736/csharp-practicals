using PolymorphismDemo.Models;

namespace PolymorphismDemo
{
    public class Program
    {
        static void Main()
        {
            Bird bird = new Bird();
            Bird duck = new Duck();
            bird.Voice();
            duck.Voice();
        }
    }
}