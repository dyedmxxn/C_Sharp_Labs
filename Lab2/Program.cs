using System;
using System.ComponentModel.DataAnnotations;

namespace Lab2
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
                    case 4:
                        Task4();
                        break;
                }
            } while (choice != 0);
        }

        public static int IntInput(string text)
        {
            int result;
            do
            {
                Console.Write($"{text}");    
            } while (!int.TryParse(Console.ReadLine(), out result));
            return result;
        }
        
        public static int VoteInput(string text)
        {
            int result;
            do
            {
                Console.Write($"{text}");    
            } while (!int.TryParse(Console.ReadLine(), out result) || result < 1 || result > 3);
            return result;
        }
        private static void Task1()
        {
            int len = IntInput("Array length: ");
            
            int[] arr = new int[len];

            for (int i = 0; i < len; i++)
            {
                arr[i] = IntInput($"Element {i + 1}: ");
            }
            PrintLine();
            PrintOneLine();
            Console.Write($"Average: {Average(arr, len)}\n");
            Console.Write($"Sum: {Sum(arr, len)}\n");
            Console.Write($"Max: {Max(arr, len)}\n");
            Console.Write($"Min: {Min(arr, len)}\n");

            void PrintLine()
            {
                Console.WriteLine("One element each line: ");
                for (int i = 0; i < len; i++)
                {
                    Console.WriteLine(arr[i]);
                }
            }

            void PrintOneLine()
            {
                Console.Write("Every element in one line: [ ");
                for (int i = 0; i < len; i++)
                {
                    Console.Write($"{arr[i]} ");
                }
                Console.Write("]\n");
            }

            int Sum(int[] array, int length)
            {
                int sum = 0;
                for (int i = 0; i < length; i++)
                {
                    sum += array[i];
                }
                return sum;
            }

            int Average(int[] array, int length)
            {
                int sum = Sum(array, length);
                return (int) MathF.Round(sum / (float) array.Length);
            }

            int Max(int[] array, int length)
            {
                int max = 0;
                for (int i = 0; i < length; i++)
                {
                    if (array[i] > max)
                    {
                        max = array[i];
                    }
                }
                return max;
            }

            int Min(int[] array, int length)
            {
                int min = array[0];
                for (int i = 0; i < length; i++)
                {
                    if (array[i] < min)
                    {
                        min = array[i];
                    }
                }
                return min;
            }
        }

        private static void Task2()
        {
            int voterCount = IntInput("Voter count: ");
            
            int[] votes = new int[voterCount];

            string voteOptions = """
                               Voting options:
                               ------------------
                               [1] - Yes;
                               [2] - No;
                               [3] - Hard to answer(Pass);
                               """;
            Console.WriteLine(voteOptions);
            for (int i = 0; i < voterCount; i++)
            {
                votes[i] = VoteInput($"Voter {i + 1}: ");
            }

            int yesVotes = CountVotes(votes, voterCount, 1);
            int noVotes = CountVotes(votes, voterCount, 2);
            int passVotes = CountVotes(votes, voterCount, 3);

            string results = $"""
                             Voting results:
                             ------------------------
                             Yes - {yesVotes} vote(s), {(int) MathF.Round(100 * (yesVotes / (float)voterCount))}%;
                             No - {noVotes} vote(s), {(int) MathF.Round(100 * (noVotes / (float)voterCount))}%;
                             Hard to answer(Pass) - {passVotes} vote(s),  {(int) MathF.Round(100 * (passVotes / (float)voterCount))}%;
                             """;
            Console.WriteLine(results);

            if (yesVotes > noVotes && yesVotes > passVotes)
            {
                Console.WriteLine("Voting result: Yes!");
            }

            if (noVotes > yesVotes && noVotes > passVotes)
            {
                Console.WriteLine("Voting result: No!");
            }
            if(passVotes > yesVotes && passVotes > noVotes)
            {
                Console.WriteLine("Voting result: Pass!");
            }

            int CountVotes(int[] array, int length, int countThis)
            {
                int count = 0;
                for (int i = 0; i < length; i++)
                {
                    if (array[i] == countThis)
                    {
                        count++;
                    }
                }

                return count;
            }
        }

        private static void Task3()
        {
            Random rnd = new Random();
            int len = rnd.Next(2, 10);
            
            int[] arr = new int[len];

            for (int i = 0; i < len; i++)
            {
                arr[i] = rnd.Next(0, 11);
            }
            Console.Write("Normal order: ");
            PrintNormal(arr, len);
            Console.Write("Reverse order: ");
            PrintReverse(arr, len);
            CountBigger(arr, len);
            Console.Write($"Is there identical neighbouring number? - {IsSameNeighbours(arr, len)}\n");
            int zeroIndex = FirstZero(arr, len);
            if (zeroIndex != len + 1)
            {
                Console.Write($"First zero element index is {zeroIndex}\n");
            }
            else
            {
                Console.Write($"There is no zero elements\n");
            }

            void PrintNormal(int[] array, int length)
            {
                Console.Write("[ ");
                for (int i = 0; i < length; i++)
                {
                    Console.Write($"{array[i]} ");
                }
                Console.Write("]\n");
            }

            void PrintReverse(int[] array, int length)
            {
                Console.Write("[ ");
                for (int i = 0; i < length; i++)
                {
                    Console.Write($"{array[(array.Length - 1) - i]} ");
                }
                Console.Write("]\n");
            }

            void CountBigger(int[] array, int length)
            {
                Console.Write("------------------------------------------------\n");
                for (int i = 0; i < length; i++)
                {
                    int count = 0;
                    for (int j = 0; j < length; j++)
                    {
                        if (array[i] < array[j])
                        {
                            count++;
                        }
                    }
                    Console.Write($"There is {count} element(s) in the array bigger than {array[i]}\n");
                }
                Console.Write("------------------------------------------------\n");
            }

            bool IsSameNeighbours(int[] array, int length)
            {
                for (int i = 0; i < length - 1; i++)
                {
                    if (array[i] == array[i + 1])
                    {
                        return true;
                    }
                }

                return false;
            }

            int FirstZero(int[] array, int length)
            {
                for (int i = 0; i < length; i++)
                {
                    if (array[i] == 0)
                    {
                        return i;
                    }
                }

                return length + 1;
            }
        }

        private static void Task4()
        {
            Random rnd = new Random();
            int row = rnd.Next(2, 10);
            int col = rnd.Next(2, 10);
            
            int[,] seats = new int[row, col];

            for (int i = 0; i < row; i++)
            {
                for (int j = 0; j < col; j++)
                {
                    seats[i, j] = rnd.Next(0, 2);
                }
            }
            PrintSeats(seats, row, col);
            int takenSeats = TakenSeats(seats, row, col);
            int mostTakenRow = MostTakenRow(seats, row, col);
            string seatsInfo = $"""
                               There are {row * col} seats.
                               {takenSeats} seat(s) are taken.
                               {(row * col) - takenSeats} seat(s) are vacant.
                               Row {mostTakenRow + 1} has the most seats taken.
                               """;
            Console.WriteLine(seatsInfo);

            void PrintSeats(int[,] matrix, int rows, int columns)
            {
                Console.Write("Seats:\n");
                for (int i = 0; i < rows; i++)
                {
                    Console.Write("[ ");
                    for (int j = 0; j < columns; j++)
                    {
                        Console.Write($"{matrix[i, j]} ");
                    }
                    Console.Write("]\n");
                }
            }

            int TakenSeats(int[,] matrix, int rows, int columns)
            {
                int taken = 0;
                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < columns; j++)
                    {
                        if (matrix[i, j] == 1)
                        {
                            taken++;
                        }
                    }
                }

                return taken;
            }

            int MostTakenRow(int[,] matrix, int rows, int columns)
            {
                int mostTakenRowIndex = 0;
                int mostTakenOnRow = 0;
                int takenOnRow;
                for (int i = 0; i < rows; i++)
                {
                    takenOnRow = 0;
                    for (int j = 0; j < columns; j++)
                    {
                        if (matrix[i, j] == 1)
                        {
                            takenOnRow++;
                        }
                    }

                    if (takenOnRow > mostTakenOnRow)
                    {
                        mostTakenOnRow = takenOnRow;
                        mostTakenRowIndex = i;
                    }
                }

                return mostTakenRowIndex;
            }
        }
    }
}