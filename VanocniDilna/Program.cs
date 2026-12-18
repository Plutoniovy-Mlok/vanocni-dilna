namespace VanocniDilna
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Vesele Vanoce!");

            List<string> gifts = new List<string> { };











            static void GiftLoop(List<string> gifts)
            {
                bool end = false;
                while (!end)
                {
                    Console.WriteLine("Zadejte dárek (nebo enter nebo 'konec' pro ukončení):");
                    string input = Console.ReadLine();
                    if (input == "" || input.ToLower() == "konec")
                    {
                        end = true;
                    }
                    else
                    {
                        gifts.Add(input);
                    }
                }
            }
            

        }
    }
}
