using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ServiceModel;

using CalculatorClient.Callbacks;
using CalculatorService.Contracts;

// client connect with server 
namespace CalculatorClient
{
    class Program
    {
        static void Main(string[] args)
        {
            // stores the callback object
            InstanceContext context = new InstanceContext(new CalculatorCallback());

            // creates a duplex channel factory (responsible of client-server communication)
            DuplexChannelFactory<ICalculatorService> factory =
                new DuplexChannelFactory<ICalculatorService>(context, "CalculatorEndpoint");

            // creates proxy service
            ICalculatorService proxy = factory.CreateChannel();

            // execute differents operations

            Console.WriteLine(proxy.Add(10));

            Console.WriteLine(proxy.Subtract(2));

            Console.WriteLine(proxy.Multiply(5));

            Console.WriteLine(proxy.Divide(4));

            //test division by zero exception
            //Console.WriteLine(proxy.Divide(0));

            // keeps the client application open
            Console.ReadLine();
        }
    }
}
