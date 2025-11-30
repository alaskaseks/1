namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //N1
            Console.WriteLine("Enter num from 1 to 100: ");
            int num = Convert.ToInt32(Console.ReadLine());
            if (num < 1 || num > 100)
            {
                Console.WriteLine("Please enter num from 1 to 100");
            }
            else if (num % 3 == 0 && num % 5 == 0)
            {
                Console.WriteLine("Fizz buzz");
            }
            else if (num % 3 == 0)
            {
                Console.WriteLine("Fizz");
            }
            else if (num % 5 == 0)
            {
                Console.WriteLine("Buzz");
            }
            ////N2
            Console.WriteLine("Enter num: ");
            int task2num = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter percent: ");
            int percent = Convert.ToInt32(Console.ReadLine());
            double result = task2num * percent / 100;
            Console.WriteLine($"result: {result}");
            ////N3
            Console.WriteLine("Enter first num: ");
            int task3num1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter second num: ");
            int task3num2 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter third num: ");
            int task3num3 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter fourth num: ");
            int task3num4 = Convert.ToInt32(Console.ReadLine());
            int task3Result = task3num4 + (task3num3 * 10) + (task3num2 * 100) + (task3num1 * 1000);
            Console.WriteLine($"\nResult: {task3Result}");
            //N6
            Console.WriteLine("Enter temperature reading: ");
            double task6num = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("temperature from Fahrenheit to Celsius = 1");
            Console.WriteLine("temperature from Celsius to Fahrenheit = 2");
            int task6num1 = Convert.ToInt32(Console.ReadLine());
            if (task6num1 == 1)
            {   
                double result1 = (task6num - 32) * 5 / 9;
                Console.WriteLine(result1);
            }
            else if (task6num1 == 2)
            {
                double result1 = task6num * 9 / 5 + 32;
                Console.WriteLine(result1);
            }
            Console.Write("Enter first num: ");
            int task7Num1 = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter second num: ");
            int task7Num2 = Convert.ToInt32(Console.ReadLine());
            if (task7Num1 > task7Num2)
            {
                int task7Temp = task7Num1;
                task7Num1 = task7Num2;
                task7Num2 = task7Temp;
            }

            Console.WriteLine("All parni nums:");
            for (int i = task7Num1; i < task7Num2; i++)
            {
                if (i % 2 == 0) Console.WriteLine(i);
            }
            Console.WriteLine();
            //N8
            Console.Write("Enter num: ");
            int task8Num = Convert.ToInt32(Console.ReadLine());
            int task8Original = task8Num;

            int task8Counter = 0;
            int task8Temp = task8Num;
            while (task8Temp > 0)
            {
                task8Counter++;
                task8Temp /= 10;
            }

            int task8Sum = 0;
            task8Temp = task8Num;
            while (task8Temp > 0)
            {
                int task8Digit = task8Temp % 10;
                int task8Pow = 1;

                for (int i = 0; i < task8Counter; i++)
                {
                    task8Pow *= task8Digit;
                }

                task8Sum += task8Pow;
                task8Temp /= 10;
            }

            if (task8Sum == task8Original)
            {
                Console.WriteLine($"{task8Original} is the Armstrong number");
            }
            else
            {
                Console.WriteLine($"{task8Original} is not an Armstrong number");
            }
            Console.WriteLine();
            //N9
            Console.Write("Enter num: ");
            int task9Num = Convert.ToInt32(Console.ReadLine());

            int task9Sum = 0;

            int task9i = 1;
            while (task9i < task9Num)
            {
                if (task9Num % task9i == 0)
                {
                    task9Sum += task9i;
                }
                task9i++;
            }

            if (task9Sum == task9Num)
            {
                Console.WriteLine($"{task9Num} is a perfect number");
            }
            else
            {
                Console.WriteLine($"{task9Num} is not a perfect number");
            }



        }
    }
}
