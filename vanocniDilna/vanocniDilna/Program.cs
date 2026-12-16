namespace vanocniDilna
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Veselé Vánoce!");

            List<string> darky = new List<string>();
            string user = " ";

            while (user != "") 
            {
                Console.WriteLine("Enter darek:");
                user = Console.ReadLine();
                if (user != "")
                {
                    darky.Add(user);
                }
            }

            int count = 1;

            foreach(string darek in darky)
            {
                Console.WriteLine($"{count}. {darek}");
                count++;
            }

            Console.WriteLine("Pocet darku: " + darky.Count);

            Console.ReadKey();
        }
    }
}
