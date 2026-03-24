using System;
using System.ComponentModel;
using System.IO;
using System.Collections.Generic;

namespace combo
{
    public enum RodzajPrzesylki
    {
        ListZwykly,
        ListPolecony,
        PaczkaZwykla,
        PaczkaEkspresowa
    }

    public enum RodzajDostawy
    {
        Paczkomat,
        Kurier,
        OdbiorWSklepie
    }

    public class Zamowienie : INotifyPropertyChanged
    {
        private RodzajPrzesylki wybranyRodzaj;
        public RodzajPrzesylki WybranyRodzaj
        {
            get => wybranyRodzaj;
            set
            {
                wybranyRodzaj = value;
                OnPropertyChanged(nameof(WybranyRodzaj));
                ObliczWartosc();
            }
        }

        private RodzajDostawy wybranyDostawa;
        public RodzajDostawy WybranyDostawa
        {
            get => wybranyDostawa;
            set
            {
                wybranyDostawa = value;
                OnPropertyChanged(nameof(WybranyDostawa));
            }
        }

        public List<RodzajPrzesylki> Rodzaje
        {
            get => new List<RodzajPrzesylki>((RodzajPrzesylki[])Enum.GetValues(typeof(RodzajPrzesylki)));
        }

        public List<RodzajDostawy> Dostawy
        {
            get => new List<RodzajDostawy>((RodzajDostawy[])Enum.GetValues(typeof(RodzajDostawy)));
        }

        public string ImieNazwisko { get; set; }
        public string Telefon { get; set; }
        public string Adres { get; set; }

        private decimal wartosc;
        public decimal Wartosc
        {
            get => wartosc;
            set
            {
                wartosc = value;
                OnPropertyChanged(nameof(Wartosc));
            }
        }

        public void ObliczWartosc()
        {
            switch (WybranyRodzaj)
            {
                case RodzajPrzesylki.ListZwykly:
                    Wartosc = 5;
                    break;
                case RodzajPrzesylki.ListPolecony:
                    Wartosc = 8;
                    break;
                case RodzajPrzesylki.PaczkaZwykla:
                    Wartosc = 12;
                    break;
                case RodzajPrzesylki.PaczkaEkspresowa:
                    Wartosc = 20;
                    break;
            }
        }

        public void ZapiszDoPliku()
        {
            File.WriteAllText("dane.txt",
                WybranyRodzaj + "\n" + WybranyDostawa + "\n" + ImieNazwisko + "\n" + Telefon + "\n" + Adres + "\n" + Wartosc);
        }

        public event PropertyChangedEventHandler PropertyChanged;
        void OnPropertyChanged(string nazwa)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nazwa));
        }

     
        }
    }
