using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;

// this interface defines the methods that the server can invoke in the client (server -> client)

namespace CalculatorService.Contracts
{
    // enables full duplex communication in WCF 
    //duplex = both sides can initiate communication
    public interface ICalculatorCallback
    {
        // the server sends the message without waiting for a response
        [OperationContract(IsOneWay = true)]

        // send the mathematical expression to the client
        void Expression(string expression);
    }
}
