using System;
using System.Collections.Generic;
using System.Text;

namespace EventsDemo.Subscribers
{
    public class Subscriber
    {
        /// <summary>
        /// acknowledge on process complete
        /// </summary>
        public void OnProcessCompleted()
        {
            Console.WriteLine("Method Invoked");
        }
    }
}
