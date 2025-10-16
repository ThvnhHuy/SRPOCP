using SRPOCP.Log;
using SRPOCP.Payment;
using SRPOCP.Shape;

namespace SRPOCP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IShape shape = new Circle(5);
            Console.WriteLine($"Area of Circle with radius {5} is {shape.Area()}");
            IShape square = new Square(4);
            Console.WriteLine($"Area of Square with side {4} is {square.Area()}");
            IShape triangle = new Triangle(3, 6);
            Console.WriteLine($"Area of Triangle with base {3} and height {6} is {triangle.Area()}");
            IShape rectangle = new Rectangle(4, 5);
            Console.WriteLine($"Area of Rectangle with width {4} and height {5} is {rectangle.Area()}");
            Console.WriteLine("-------------------------------");

            ILogger fileLogger = new FileLogger();
            Logger logger = new Logger(fileLogger);
            logger.Log("This is a log message to file.");

            ILogger logger1 = new DatabaseLogger();
            Logger logger2 = new Logger(logger1);
            logger2.Log("This is a log message to database.");
            Console.WriteLine("-------------------------------");

            IPaymentProcessor paypalPayment = new PayPalPayment();
            PaymentGateway paymentGateway = new PaymentGateway(paypalPayment);
            paymentGateway.ProcessPayment(100.00m);
            IPaymentProcessor momoPayment = new MomoPayment();
            PaymentGateway paymentGateway1 = new PaymentGateway(momoPayment);
            paymentGateway1.ProcessPayment(200.00m);
            Console.WriteLine("-------------------------------");
        }
    }
}
