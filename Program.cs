using System;

namespace DataTypeConversion
{
    class Task3
    {
        static void Main(string[] args)
        {
            Console.WriteLine("----- Task 3: Data Types and Type Conversion -----\n");

            byte smallByte = 200;
            short shortNum = 15000;
            int wholeNumber = 42;
            long longValue = 9876543210L;
            float piApprox = 3.1416f;
            double eValue = 2.71828;
            decimal priceValue = 1299.99m;
            char gradeLetter = 'A';
            bool isCompleted = false;

            string intAsString = wholeNumber.ToString();
            double parsedDouble = Convert.ToDouble("3.14");

            Console.WriteLine($"byte -> smallByte = {smallByte}");
            Console.WriteLine($"short -> shortNum = {shortNum}");
            Console.WriteLine($"int -> wholeNumber = {wholeNumber}");
            Console.WriteLine($"long -> longValue = {longValue}");
            Console.WriteLine($"float -> piApprox = {piApprox}");
            Console.WriteLine($"double -> eValue = {eValue}");
            Console.WriteLine($"decimal -> priceValue = {priceValue}");
            Console.WriteLine($"char -> gradeLetter = '{gradeLetter}'");
            Console.WriteLine($"bool -> isCompleted = {isCompleted}");
            Console.WriteLine($"Converted int (42) → string: \"{intAsString}\"  [Type: {intAsString.GetType().Name}]");
            Console.WriteLine($"Converted string (\"3.14\") → double: {parsedDouble}  [Type: {parsedDouble.GetType().Name}]");

            Console.WriteLine("\n----- End of Task 3 -----");
        }
    }
}
