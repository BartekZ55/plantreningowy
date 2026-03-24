using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Windows;

namespace godziny
{
    public partial class MainWindow : Window
    {
        ObservableCollection<SiatkaGodzin> planTygodnia;

        public MainWindow()
        {
            InitializeComponent();
            planTygodnia = new ObservableCollection<SiatkaGodzin>();
            WypelnijListe();
            this.DataContext = planTygodnia;
        }

        private void WypelnijListe()
        {
            if (File.Exists("siatka.txt"))
            {
                string[] linie = File.ReadAllLines("siatka.txt");
                foreach (var l in linie)
                    planTygodnia.Add(new SiatkaGodzin(l));
            }
            else
            {
                planTygodnia.Add(new SiatkaGodzin("Poniedziałek", new TimeOnly(8, 00), new TimeOnly(16, 0), true));
                planTygodnia.Add(new SiatkaGodzin("Wtorek", new TimeOnly(8, 00), new TimeOnly(16, 0), true));
                planTygodnia.Add(new SiatkaGodzin("Środa", new TimeOnly(8, 00), new TimeOnly(16, 0), true));
                planTygodnia.Add(new SiatkaGodzin("Czwartek", new TimeOnly(8, 00), new TimeOnly(16, 0), true));
                planTygodnia.Add(new SiatkaGodzin("Piątek", new TimeOnly(8, 00), new TimeOnly(16, 0), true));
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string tekst = "";
            foreach (var item in planTygodnia)
                tekst += item.ToString() + "\n";

            File.WriteAllText("siatka.txt", tekst);
            MessageBox.Show("Zapisano!", "OK");
        }
    }
}