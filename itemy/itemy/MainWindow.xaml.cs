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

namespace itemy
{
    public partial class MainWindow : Window
    {
        public List<Imie> Imiona { get; set; }

        public MainWindow()
        {
            InitializeComponent();

            Imiona = new List<Imie>
            {
                new Imie { Nazwa = "Jan", Plec = "M" },
                new Imie { Nazwa = "Kasia", Plec = "K" },
                new Imie { Nazwa = "Piotr", Plec = "M" },
                new Imie { Nazwa = "Anna", Plec = "K" }
            };

            DataContext = this;
        }
    }

    public class Imie
    {
        public string Nazwa { get; set; }
        public string Plec { get; set; }
    }
}