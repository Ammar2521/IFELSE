namespace IFELSE
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("hur gammal är du? ");
            string ageinput = Console.ReadLine();

            if (!int.TryParse(ageinput.Trim(), out int age) || age < 18 )
            {
                Console.WriteLine("Du måste vara 18 år för att köra bil");
            }

            Console.WriteLine("Har du giltigt körkort? (ja)");
            string licenseinput = Console.ReadLine().Trim().ToLower();

            bool hasLicense;
            if (licenseinput == "ja")
            {
                hasLicense = true;
            }
            else if (licenseinput == "nej")
            {
                hasLicense = false;
            }
            else
            {
                Console.WriteLine("det där var inte ett giltigt svar, ja eller nej");
                return;
            }

            if (age >= 18 && hasLicense)
            {
                Console.WriteLine("Du är gammal nog att köra bil och har giltigt körkort");
            }
            else
            {
                Console.WriteLine("Du är inte gammal nog att köra bil eller har inte giltigt körkort");
            }
        }
    }
}
