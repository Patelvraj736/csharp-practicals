using EventsDemo.Delegates;

namespace EventsDemo.Services;

public class ProcessBusinessLogic
{
    //event
    public event Notify? ProcessCompleted;

    /// <summary>
    /// Process will be start
    /// </summary>
    public void StartProcess()
    {
        Console.WriteLine("Process Started!");
        Thread.Sleep(5000);
        OnProcessCompleted();
    }
    protected virtual void OnProcessCompleted()
    {
        ProcessCompleted?.Invoke();
    }
}
