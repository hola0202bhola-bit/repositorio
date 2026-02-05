using System;

namespace MinAndPrimeChecker
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Evaluando el menor de 3 números y comprobando si es primo.");

            // Example usage:
            FindMinAndCheckPrime(10, 7, 15);
            FindMinAndCheckPrime(29, 30, 31);
            FindMinAndCheckPrime(4, 6, 8);
            FindMinAndCheckPrime(2, 3, 5); // Smallest prime
            FindMinAndCheckPrime(1, 2, 3); // 1 is not prime
            FindMinAndCheckPrime(-5, 0, 10); // Negative numbers are not prime
        }

        /// <summary>
        /// Finds the smallest of three numbers and checks if it's a prime number.
        /// </summary>
        /// <param name="num1">The first number.</param>
        /// <param name="num2">The second number.</param>
        /// <param name="num3">The third number.</param>
        static void FindMinAndCheckPrime(int num1, int num2, int num3)
        {
            int min = Math.Min(num1, Math.Min(num2, num3));

            Console.WriteLine($"\nNúmeros: {num1}, {num2}, {num3}");
            Console.WriteLine($"El número menor es: {min}");

            if (IsPrime(min))
            {
                Console.WriteLine($"El número {min} ES primo.");
            }
            else
            {
                Console.WriteLine($"El número {min} NO es primo.");
            }
        }

        /// <summary>
        /// Checks if a given number is a prime number.
        /// A prime number is a natural number greater than 1 that has no positive divisors other than 1 and itself.
        /// </summary>
        /// <param name="number">The number to check.</param>
        /// <returns>True if the number is prime, false otherwise.</returns>
        static bool IsPrime(int number)
        {
            if (number <= 1)
            {
                return false; // Numbers less than or equal to 1 are not prime
            }
            if (number == 2)
            {
                return true; // 2 is the only even prime number
            }
            if (number % 2 == 0)
            {
                return false; // Other even numbers are not prime
            }

            // Check for divisors from 3 up to the square root of the number
            // Increment by 2 to check only odd divisors
            for (int i = 3; i * i <= number; i += 2)
            {
                if (number % i == 0)
                {
                    return false; // Found a divisor, so it's not prime
                }
            }
            return true; // No divisors found, it's prime
        }
    }
}