using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ServiceModel;
using CalculatorService.Contracts;

// implementes the calculator service logic

namespace CalculatorService.Services
{
    // each client keep its own result and its own mathematical expression
    [ServiceBehavior(InstanceContextMode = InstanceContextMode.PerSession)]
    public class CalculatorService : ICalculatorService
    {
        private double result = 0;
        private string expression = "";

        // used to obtain the callback channel
        private ICalculatorCallback Callback
        {
            get
            {
                return OperationContext.Current .GetCallbackChannel<ICalculatorCallback>();
            }
        }

        public double Add(double num)
        {
            result += num;

            if (expression == "") expression = num.ToString();
            else expression += "+" + num;

            Callback.Expression(expression);

            return result;
        }

        public double Subtract(double num)
        {
            result -= num;
            expression += "-" + num;

            Callback.Expression(expression);

            return result;
        }

        public double Multiply(double num)
        {
            result *= num;
            expression += "*" + num;

            Callback.Expression(expression);

            return result;
        }

        public double Divide(double num)
        {
            if (num == 0) throw new DivideByZeroException();

            result /= num;
            expression += "/" + num;

            Callback.Expression(expression);

            return result;
        }

        public void Clear()
        {
            result = 0;
            expression = "";

            // notify client that the expression is erased
            Callback.Expression("Expression cleared");
        }
    }
}
