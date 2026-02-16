using System;
using System.Threading;

namespace Lab1
{
    class Program
    {
        static void Main(string[] args)
        {
            int choice;
            do
            {
                Console.Write("Enter task number (0 to exit): ");
                choice = Convert.ToInt32(Console.ReadLine());
                
                switch (choice) 
                {
                    case 1:
                        Task1();
                        break;
                    case 2:
                        Task2();
                        break;
                    case 3:
                        Task3();
                        break;
                }
            } while (choice != 0);
        }

        public static void Task1()
        {
            Console.Write("Item: ");
            string item = Console.ReadLine();
            
            Console.Write("Price: ");
            int price = Convert.ToInt32(Console.ReadLine());
            
            Console.Write("Amount: ");
            int amount = Convert.ToInt32(Console.ReadLine());

            float tax = 0.2f;
            int total = price * amount;
            int totalTax = (int) MathF.Round(total * tax);
            int totalTaxInc = total + totalTax;

            string receipt = $"""
                              Receipt
                              -----------------
                              Item: {item}
                              Price: {price}
                              Amount: {amount}
                              Total(no tax): {total}
                              Tax(20%): {totalTax}
                              Total(tax included): {totalTaxInc}
                              """;
            
            Console.WriteLine(receipt);
        }

        public static void Task2()
        {
            Console.Write("Grade amount: ");
            int amount = Convert.ToInt32(Console.ReadLine());

            int[] grades = new int[amount];
            for (int i = 0; i < amount; i++)
            {
                Console.Write($"Grade {i + 1}: ");
                grades[i] = Convert.ToInt32(Console.ReadLine());
            }
            Console.Write("Grades array:");
            PrintArray(grades, amount);
            
            float avg = Average(grades, amount);
            Console.WriteLine($"Average: {avg}");
            Console.WriteLine($"Excellent grades: {Excellent(grades, amount)}");
            Console.WriteLine($"Bad grades: {Bad(grades, amount)}");
            Console.WriteLine($"Academical performance: {Performance(avg)}");
            void PrintArray(int[] array, int size)
            {
                Console.Write("[ ");
                for (int i = 0; i < size; i++)
                {   
                    Console.Write($"{array[i]} ");
                }
                Console.Write("]");
                Console.Write("\n");
            }
            float Average(int[] array, int size)
            {
                int sum = 0;
                for(int i = 0; i < size; i++) {
                    sum += array[i];
                }
                float average = sum / (float) amount;
                return MathF.Round(average,2);
            }

            int Excellent(int[] array, int size)
            {
                int count = 0;
                for (int i = 0; i < size; i++)
                {
                    if (array[i] >= 90)
                    {
                        count++;
                    }
                }
                return count;
            }
            
            int Bad(int[] array, int size)
            {
                int count = 0;
                for (int i = 0; i < size; i++)
                {
                    if (array[i] < 60)
                    {
                        count++;
                    }
                }
                return count;
            }

            string Performance(float average)
            {
                if (average < 35)
                {
                    return "Failing";
                }

                if (average > 35 && average < 60)
                {
                    return "Barely passing";
                }

                if (average > 60 && average < 85)
                {
                    return "Well done";
                }

                if (average > 85)
                {
                    return "Excellent";
                }

                else
                {
                    return "Unidentified";
                }
            }
        }

        public static void Task3()
        {
            int initialValue = Value();
            int choice;
            do
            {
                string menu = """
                              Menu
                              -----------------
                              [0] - Exit
                              [1] - Addition
                              [2] - Subtraction
                              [3] - Multiplication
                              [4] - Division
                              [5] - Show
                              [6] - Clear
                              """;
                Console.WriteLine(menu);
                Console.Write("Choice: ");
                choice = Convert.ToInt32(Console.ReadLine());
                
                switch (choice) 
                {
                    case 1:
                        initialValue = Add(initialValue);
                        Thread.Sleep(3000);
                        break;
                    case 2:
                        initialValue = Sub(initialValue);
                        Thread.Sleep(3000);
                        break;
                    case 3:
                        initialValue = Mult(initialValue);
                        Thread.Sleep(3000);
                        break;
                    case 4:
                        initialValue = Div(initialValue);
                        Thread.Sleep(3000);
                        break;
                    case 5:
                        Console.WriteLine($"Initial value: {initialValue}");
                        Thread.Sleep(3000);
                        break;
                    case 6:
                        initialValue = Value();
                        break;
                }
            } while (choice != 0);

            int Value()
            {
                Console.Write("Enter value: ");
                return Convert.ToInt32(Console.ReadLine());
            }

            int Add(int initValue)
            {
                int secondValue = Value();
                int result = initValue + secondValue;
                Console.WriteLine($"{initValue} + {secondValue} = {result}");
                return result;
            }

            int Sub(int initValue)
            {
                int secondValue = Value();
                int result = initValue - secondValue;
                Console.WriteLine($"{initValue} - {secondValue} = {result}");
                return result;
            }

            int Mult(int initValue)
            {
                int secondValue = Value();
                int result =  initValue * secondValue;
                Console.WriteLine($"{initValue} * {secondValue} = {result}");
                return result;
            }

            int Div(int initValue)
            {
                int secondValue = Value();
                int result = (int) MathF.Round(initValue / (float) secondValue);
                Console.WriteLine($"{initValue} / {secondValue} = {result}");
                return result;
            }
        }
    }
}