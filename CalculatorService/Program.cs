using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ServiceModel;
using CalculatorService.Services;

// start the WCF service
namespace CalculatorService
{
    class Program
    {
        static void Main(string[] args)
        {
            // host and publish the WCF service
            ServiceHost host =
                //class that implement the service
                new ServiceHost(typeof(Services.CalculatorService));

            // open the service and start listening
            host.Open();

            Console.WriteLine("Service running...");
            Console.ReadLine();

            host.Close();
        }
    }
}
