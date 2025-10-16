using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRPOCP.Payment
{
    public class PayPalPayment: IPaymentProcessor
    {
        public void ProcessPayment(decimal amount)
        {
            // Simulate PayPal payment processing logic
            Console.WriteLine($"Processing PayPal payment of {amount:C}");
            // Here you would integrate with PayPal's SDK or API
        }
    }
}
