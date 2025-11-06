namespace Switchar3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Write("Skriv något: ");
                string input = Console.ReadLine();
                Console.Clear();

                bool isNumber = int.TryParse(input, out int number);
                if (isNumber == true)
                {
                    switch (number)
                    {
                        case 0:
                            Console.WriteLine("Du skrev noll");
                            break;
                        case 1:
                        case 2:
                            Console.WriteLine("Du valde en etta eller tvåa");
                            break;
                        case 15:
                            Console.WriteLine("Femton är ditt nummer tydligen!");
                            break;
                        default:
                            Console.WriteLine("Du valde inte 0, 1 eller 15");
                            break;
                    }
                }
                else
                {
                    switch (input)
                    {
                        case "hej":
                            Console.WriteLine("Hej på dig");
                            break;
                        case "hur mår du":
                        case "läget":
                            Console.WriteLine("Bara finfint.");
                            break;
                        case "hejdå":
                            Console.WriteLine("Hej då, ha det bra");
                            break;
                    }
                }
            }
        }        
    }
}
