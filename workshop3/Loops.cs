using System;

namespace Workshop3
{
    //Tasks 5: Loops//
    class Loops
    {
        public void Sum()
        {
            Console.Write("Enter a number N: ");
            int N = int.Parse(Console.ReadLine());
            int sum = 0;

            for (int i = 1; i <= N; i++)
            {
                sum += i;
            }
            Console.WriteLine("Sum from 1 to " + N + " is: " + sum);
        }

        public void Numbers()
        {
            int i = 1;
            while (i <= 20)
            {
                if (i % 4 == 0)
                {
                    i++;
                    continue;
                }

                if (i == 15)
                    break;

                Console.WriteLine(i);
                i++;
            }
        }

        public void SumArray()
        {
            int[] numbers = { 2, 5, 8, 10, 3 };
            int sum = 0;

            foreach (int num in numbers)
            {
                sum += num;
            }
            Console.WriteLine("Sum of array elements: " + sum);
        }
    }
}
