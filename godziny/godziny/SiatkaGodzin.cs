using System;

namespace godziny
{
    public class SiatkaGodzin
    {
        public string DzienTygodnia { get; set; }
        public TimeOnly GodzinaOd { get; set; }
        public TimeOnly GodzinaDo { get; set; }
        public bool Potwierdzone { get; set; }

     
        public SiatkaGodzin(string dzien, TimeOnly od, TimeOnly do_, bool potw)
        {
            DzienTygodnia = dzien;
            GodzinaOd = od;
            GodzinaDo = do_;
            Potwierdzone = potw;
        }

        public override string ToString()
        {
            return $"{DzienTygodnia};{GodzinaOd};{GodzinaDo};{Potwierdzone}";
        }

        public SiatkaGodzin(string linia)
        {
            string[] t = linia.Split(';');
            DzienTygodnia = t[0];
            GodzinaOd = TimeOnly.Parse(t[1]);
            GodzinaDo = TimeOnly.Parse(t[2]);
            Potwierdzone = bool.Parse(t[3]);
        }
    }
}