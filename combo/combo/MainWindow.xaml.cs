using System.Windows;

namespace combo
{
    public partial class MainWindow : Window
    {
        public Zamowienie Dane { get; set; }

        public MainWindow()
        {
            InitializeComponent();
            Dane = new Zamowienie();
            Dane.WybranyRodzaj = RodzajPrzesylki.ListZwykly;
            Dane.WybranyDostawa = RodzajDostawy.Paczkomat;
            DataContext = Dane;
        }

        private void Nadaj_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Dane.ImieNazwisko) ||
                string.IsNullOrWhiteSpace(Dane.Telefon) ||
                string.IsNullOrWhiteSpace(Dane.Adres))
            {
                MessageBox.Show("Wypełnij wszystkie pola");
            }
            else
            {
                Dane.ObliczWartosc();
                MessageBox.Show("Przesyłka została nadana");
            }
        }

        private void Zapisz_Click(object sender, RoutedEventArgs e)
        {
            Dane.ZapiszDoPliku();
            MessageBox.Show("Zapisano dane");
        }

        private void Anuluj_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}