using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CalculatorService.Contracts;

namespace CalculatorClient.Callbacks
{
    // defines what the client does when the server sends callback message
    internal class CalculatorCallback : ICalculatorCallback
    {
        //method called by the server
        public void Expression(string expression)
        {
            Console.WriteLine( "Expression: " + expression);
        }
    }
}
