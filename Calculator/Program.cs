namespace Calculator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> history = new List<string>();
            Console.WriteLine("-------SMART CALCULATOR-------");
            int choice;
            do
            {
                Console.WriteLine("\n1)ADD");
                Console.WriteLine("2)SUBTRACT");
                Console.WriteLine("3)MULTIPLICATION");
                Console.WriteLine("4)DIVISION");
                Console.WriteLine("5)Show history");
                Console.WriteLine("0)Exit");
                choice = Convert.ToInt32(Console.ReadLine());
                if (choice == 0) break;
                if (choice == 5)
                {
                    Console.WriteLine("Calculator history");
                    if (history.Count == 0)
                    {
                        Console.WriteLine("Historyis empty yet!");
                    }






                    foreach (string i in history)
                    {
                        Console.WriteLine(i);
                    }

                    continue;

                }


                Console.WriteLine("Enter your first number:");
                double a = Convert.ToDouble(Console.ReadLine());
                Console.WriteLine("Enter your second number:");
                double b = Convert.ToDouble(Console.ReadLine());
                Calculator cals = new Calculator(a, b);
                double result = 0;
                string operation = "";
                switch (choice)
                {
                    case 1:
                        result = cals.Add(a, b);
                        operation = ($"{a}+{b}={result}");
                        break;
                    case 2:
                        result = cals.Sub(a, b);
                        operation = ($"{a}-{b}={result}");
                        break;
                    case 3:
                        result = cals.Mul(a, b);
                        operation = ($"{a}*{b}={result}");
                        break;
                    case 4:
                        result = cals.Div(a, b);
                        operation = ($"{a}/{b}={result}");
                        break;
                    default:
                        Console.WriteLine("Error!");
                        continue;
                }
                Console.WriteLine($"{result}={operation}");
                history.Add(operation);


            }
            while (choice != 0);
            Console.WriteLine("\nThank you using smart calculator");

        }
    }
    class Calculator
    {
        public double num1, num2, result;
        public Calculator(double a, double b)
        {
            num1 = a;
            num2 = b;
        }
        public double Add(double num1, double num2)
        {
            return (num1 + num2);
        }
        public double Sub(double num1, double num2)
        {
            return num1 - num2;
        }
        public double Mul(double num1, double num2)
        {
            return num1 * num2;
        }
        public double Div(double num1, double num2)
        {
            if (num2 == 0)
            {
                Console.WriteLine("Error:Division by zero ");
                return 0;
            }
            else
            {
                return num1 / num2;
            }
        }

    }
}
