using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssignmentOOP07
{
    public class Maths
    {
        private static int operationCount = 0;
        public static int Add(int a, int b)
        {
            operationCount++;
            return a + b;
        }
        public static int Subtract(int a, int b)
        {
            operationCount++;
            return a - b;
        }
        public static int Multiply(int a, int b)
        {
            operationCount++;
            return a * b;
        }
        public static double Divide(int a, int b)
        {
            operationCount++;
            if (b == 0)
            {
                Console.WriteLine("Error: Division by zero is not allowed.");
                
            }
            return (double)a / b;
        }
        public static double Power(int a, int b)
        {
            operationCount++;

            return a % b;
        }
        public static double Average(double[] numbers)
        {
            operationCount++;
           double sum = 0;
            foreach (double num in  numbers)
            {
                sum += num;
            }
            return sum / numbers.Length;
        }
        public static void ShowOperationCount()
        {
            Console.WriteLine($"Total operations performed: {operationCount}");
        }


    }
}
