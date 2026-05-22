using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;

// defines all the operations that the client can call remotely (client -> server)
namespace CalculatorService.Contracts
{

    // defines a WCF service
    [ServiceContract(
        // specifies which interface can use the server to call the client (enables full duplex communication)
    CallbackContract = typeof(ICalculatorCallback),
        // allow each client to maintain its own state (without this the result would be incorrect)
    SessionMode = SessionMode.Required)]
    public interface ICalculatorService
    {
        [OperationContract]
        double Add(double num);

        [OperationContract]
        double Subtract(double num);

        [OperationContract]
        double Multiply(double num);

        [OperationContract]
        double Divide(double num);

        [OperationContract]
        void Clear();
    }
}
