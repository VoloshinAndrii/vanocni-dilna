using System;
using System.Collections.Generic;
using System.Text;

namespace vanocniDilna
{
    internal class Darek
    {
        public string Nazev {  get; set; }
        public double Cena { get; set; }

        public Darek(string nazev, double cena)
        {
            Nazev = nazev;
            Cena = cena;
        }

        public override string? ToString()
        {
            return $"{Nazev}, {Cena}";
        }
    }
}
