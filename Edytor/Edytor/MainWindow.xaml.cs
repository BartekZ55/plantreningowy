using Microsoft.Win32;
using System.IO;
using System.Windows;
using System.Windows.Controls;
namespace Edytor

{

    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private void Nowy_Click(object sender, RoutedEventArgs e)
        {
            PoleTekstowe.Text = "";
        }
        private void Otworz_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog okno = new OpenFileDialog();
            if (okno.ShowDialog() == true)
            {
                PoleTekstowe.Text = File.ReadAllText(okno.FileName);
            }
        }
        private void Zapisz_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog okno = new SaveFileDialog();
            if (okno.ShowDialog() == true)
            {
                File.WriteAllText(okno.FileName, PoleTekstowe.Text);
            }
        }
        private void Zamknij_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
        private void Kopiuj_Click(object sender, RoutedEventArgs e)
        {
            PoleTekstowe.Copy();
        }
        private void Wytnij_Click(object sender, RoutedEventArgs e)
        {
            PoleTekstowe.Cut();
        }
        private void Wklej_Click(object sender, RoutedEventArgs e)
        {
            PoleTekstowe.Paste();
        }
        private void ZawijajWiersze_Click(object sender, RoutedEventArgs e)
        {
            if (PoleTekstowe.TextWrapping == TextWrapping.NoWrap)
                PoleTekstowe.TextWrapping = TextWrapping.Wrap;
            else
                PoleTekstowe.TextWrapping = TextWrapping.NoWrap;
        }
        private void PowiekszTekst_Click(object sender, RoutedEventArgs e)
        {
            PoleTekstowe.FontSize += 2;
        }
    }
}
