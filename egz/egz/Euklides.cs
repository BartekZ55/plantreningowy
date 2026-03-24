using System;
using System.Collections.Generic;
using System.Text;

namespace egz
{
   class Euklides
    {
        public static int Algorytm(int a, int b)
        {
            while (a != b)
            {
                if (a > b) a = a - b;
                else b = b - a;
            }
            return a;
        }

    }
}
