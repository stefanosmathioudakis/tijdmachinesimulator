
namespace tijdmachinesimulator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "tijdmachine simulator";

            Console.WriteLine("Hey welkom bij de tijdmachine simulator! Voor wij beginnen moet je eerst iets invullen.");
            Console.WriteLine("Druk op ENTER om verder te gaan...");
            Console.ReadLine(); // wachten op enter

            Console.Write("Voer het jaar in waar je naartoe wilt gaan: ");
            string input = Console.ReadLine();

            if (!int.TryParse(input, out int year))
            {
                Console.WriteLine("Ongeldige invoer. Vul het juiste getal in!");
                return;
            }

            StartTijdmachine(year);
        }

        static void StartTijdmachine(year);
        {
        Console.WriteLine("/nInitialiseren.....");
        loading();
        Console.WriteLine($"Coordinaten ingesteld op jaar {year}.");
        }
    }
}
