namespace AssignmentOOP07
{
    public class Program
    {       
        public static void Main()
        {
            Console.WriteLine("Add = " + Maths.Add(5, 3));
            Console.WriteLine("Subtract =  " + Maths.Subtract(5, 3));
            Console.WriteLine("Multiply = " + Maths.Multiply(5, 3));
            Console.WriteLine("Divide = " + Maths.Divide(5, 3));
            Console.WriteLine("Power = " + Maths.Power(5, 3));
            double[] numbers = { 1.0, 2.0, 3.0, 4.0, 5.0 };
            Console.WriteLine("Average = " + Maths.Average(numbers));
            Maths.ShowOperationCount();

        }
    }
}
