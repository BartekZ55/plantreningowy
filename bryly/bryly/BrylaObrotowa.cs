using System;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bryly
{
    public class BrylaObrotowa : INotifyPropertyChanged
    {
        string nazwa = "Stożek";
        double wysokosc = 1;
        double promien = 1;
        double objetosc;
        double poleCalkowite;

        public string Nazwa
        {
            get { return nazwa; }
            set { nazwa = value; OnPropertyChanged("Nazwa"); }
        }

        public double Wysokosc
        {
            get { return wysokosc; }
            set { wysokosc = value; OnPropertyChanged("Wysokosc"); }
        }

        public double Promien
        {
            get { return promien; }
            set { promien = value; OnPropertyChanged("Promien"); }
        }

        public double Objetosc
        {
            get { return objetosc; }
            set { objetosc = value; OnPropertyChanged("Objetosc"); }
        }

        public double PoleCalkowite
        {
            get { return poleCalkowite; }
            set { poleCalkowite = value; OnPropertyChanged("PoleCalkowite"); }
        }

        public void Oblicz()
        {
            if (Nazwa == "Stożek")
            {
                double l = Math.Sqrt(Promien * Promien + Wysokosc * Wysokosc);
                Objetosc = Math.PI * Promien * Promien * Wysokosc / 3;
                PoleCalkowite = Math.PI * Promien * (Promien + l);
            }
            else
            {
                Objetosc = Math.PI * Promien * Promien * Wysokosc;
                PoleCalkowite = 2 * Math.PI * Promien * (Promien + Wysokosc);
            }

            OnPropertyChanged("Objetosc");
            OnPropertyChanged("PoleCalkowite");
        }

        public event PropertyChangedEventHandler PropertyChanged;
        void OnPropertyChanged(string nazwa)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nazwa));
        }
    }
}