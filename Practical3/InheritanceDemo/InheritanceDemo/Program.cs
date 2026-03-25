using InheritanceDemo.Models;

namespace InheritanceDemo
{
    public class Program
    {
        static void Main()
        {
            Team SimTeam = new Team("SimTeam");

            Console.WriteLine(SimTeam.printInfo());
        }
    }
}