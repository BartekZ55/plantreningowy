using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace waga
{
    public class Oblicz
    {
        public double Waga { get; set; }
        public double Wzrost { get; set; }

        public Oblicz(double waga, double wzrost)
        {
            Waga = waga;
            Wzrost = wzrost;
        }

        public double WynikBMI()
        {
            return Waga / (Wzrost * Wzrost);
        }
    }
}


