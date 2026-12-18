namespace VanocniDilna
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Vesele Vanoce!");

            List<Present> gifts = new List<Present> { };
            GiftLoop(gifts);
            Console.WriteLine(ListPrint(gifts));
            Console.WriteLine("Zadejte výšku stromku:");
            string inputHeight = Console.ReadLine();
            int height;
            while (!int.TryParse(inputHeight, out height))
            {
                Console.WriteLine("Zadejte výšku stromku:");
                inputHeight = Console.ReadLine();
            }
            Console.WriteLine(Tree(height));
            Console.ReadLine();


            static void GiftLoop(List<Present> gifts)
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
                        int price;
                        string inputPrice = Console.ReadLine();
                        while (!int.TryParse(inputPrice, out price))
                        {
                            Console.WriteLine("Zadejte cenu dárku:");
                            inputPrice = Console.ReadLine();
                        }
                        gifts.Add(new Present(input, price));
                    }
                }
            }
            
            static string ListPrint(List<Present> gifts)
            {
                string output = "Seznam dárků:\n";
                foreach (Present gift in gifts)
                {
                    output += "- " + gift.Name + "Cena: " + gift.Price + " Kč\n";
                }
                return output;
            }

            static string Tree(int height)
            {
                string tree = "";
                for (int i = 0; i < height; i++)
                {
                    tree += new string(' ', height - i);
                    tree += new string('*', i * 2 + 1);
                    tree += new string(' ', height - i);
                    tree += "\n";
                }
                for (int i = 0; i < height / 5; i++)
                {
                    tree += new string(' ', height -1);
                    tree += "| |";
                    tree += new string(' ', height - 1);
                    tree += "\n";
                }
                return tree;
            }
        }
    }
}
