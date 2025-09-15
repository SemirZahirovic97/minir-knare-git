namespace miniräknare_github
{
    internal class Program
    {
        static void Main(string[] args)
        {
           Console.WriteLine("Välj en operation:");

              Console.WriteLine("1. Addition");

            Console.WriteLine("2. Subtraktion");

            Console.WriteLine("3. Multiplikation");

            Console.WriteLine("4. Division");

            int val = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Ange det första talet:");

            double num1 = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Ange det andra talet:");

            double num2 = Convert.ToDouble(Console.ReadLine());

            static double Addition(double a, double b)
            {
                return a + b;
            }
            static double Subtraktion(double a, double b)
            {
                return a - b;
            }
            static double Multiplikation(double a, double b)
            {
                return a * b;
            }
            static double Division(double a, double b)
            {
                if (b == 0)
                {
                    Console.WriteLine("Fel: Division med noll är inte tillåten.");
                    return double.NaN; // Returnerar NaN för att indikera fel
                }
                return a / b;
            }
            switch (val)
            {
                case 1:
                    Console.WriteLine("Resultat: " + Addition(num1, num2));
                    break;
                case 2:
                    Console.WriteLine("Resultat: " + Subtraktion(num1, num2));
                    break;
                case 3:
                    Console.WriteLine("Resultat: " + Multiplikation(num1, num2));
                    break;
                case 4:
                    Console.WriteLine("Resultat: " + Division(num1, num2));
                    break;
                default:
                    Console.WriteLine("Fel: Ogiltigt val.");
                    break;
            }




        }
    }
}
