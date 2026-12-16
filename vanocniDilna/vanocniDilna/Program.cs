namespace vanocniDilna
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Veselé Vánoce!");

            List<Darek> darky = new List<Darek>();
            string nazev = " ";
            double cena = 0;

            while (nazev != "") 
            {
                Console.WriteLine("Enter darek:");
                nazev = Console.ReadLine();
                if (nazev != "")
                {
                    Console.WriteLine("Enter cena:");
                    cena = Double.Parse(Console.ReadLine());
                    darky.Add(new Darek(nazev, cena));
                }
            }

            int count = 1;
            double sum = 0;

            foreach(Darek darek in darky)
            {
                Console.WriteLine($"{count}. {darek.ToString()}");
                sum += darek.Cena;
                count++;
            }

            Console.WriteLine("Pocet darku: " + darky.Count);
            Console.WriteLine("Celkova cena: " + sum);

            Console.ReadKey();
        }
    }
}
