namespace PolymorphismDemo.Models
{
    public class Duck : Bird
    {
        public override void Voice()
        {
            Console.WriteLine("Quack Quack");
        }
    }
}
