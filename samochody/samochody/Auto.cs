using System;
using System.Collections.Generic;
using System.Text;

namespace samochody
{
    public enum RodzajNapedu
    {
        Benzynowy,
        Diesel,
        Hybrydowy,
        Elektryczny
    }

    public class Auto
    {
        public string Marka { get; set; }
        public string Model { get; set; }
        public RodzajNapedu RodzajNapedu { get; set; }
    }
}