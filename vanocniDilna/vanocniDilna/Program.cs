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

            while (user != "") {
                Console.WriteLine("Enter darek:");
                user = Console.ReadLine();
                darky.Add(user);
            } 
        }
    }
}
