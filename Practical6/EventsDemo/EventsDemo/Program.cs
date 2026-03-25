using EventsDemo.Services;
using EventsDemo.Subscribers;

namespace EventsDemo
{
    class Program
    {
        static void Main()
        {
            ProcessBusinessLogic process = new ProcessBusinessLogic();
            Subscriber subscriber = new Subscriber();
            process.ProcessCompleted += subscriber.OnProcessCompleted;

            process.StartProcess();
        }
    }
}