using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace egz
{
    public partial class MainWindow : Window
    {
        string haslo = "";
        Random los = new Random();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void generuj_Click(object sender, RoutedEventArgs e)
        {
            string male = "abcdefghijklmnopqrstuvwxyz";
            string duze = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            string cyfry = "0123456789";
            string znaki = "!@#$%^&*()_+-=";

            int dl = int.Parse(dlugoscBox.Text);
            haslo = "";

            for (int i = 0; i < dl; i++)
                haslo += male[los.Next(male.Length)];

            if (literyBox.IsChecked == true) haslo = duze[los.Next(duze.Length)] + haslo.Substring(1);
            if (cyfryBox.IsChecked == true && haslo.Length > 0) haslo = cyfry[los.Next(cyfry.Length)] + haslo.Substring(1);
            if (znakiBox.IsChecked == true && haslo.Length > 1)
                haslo = haslo[0].ToString() + znaki[los.Next(znaki.Length)].ToString() + haslo.Substring(2);

            MessageBox.Show("Wygenerowane hasło: " + haslo);
        }

        private void zatwierdz_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(imieBox.Text + " " + nazwiskoBox.Text + "\n" +
                            stanowiskoBox.Text + "\nHasło: " + haslo);
        }
    }
}