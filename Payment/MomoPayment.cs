using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRPOCP.Payment
{
    public class MomoPayment: IPaymentProcessor
    {
        public void ProcessPayment(decimal amount)
        {
            // Simulate Momo payment processing logic
            Console.WriteLine($"Processing Momo payment of {amount:C}");
            // Here you would integrate with Momo's SDK or API
        }
    }
}
