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

namespace powtorzenie
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void PrzyciskPrzeslij_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Wiadomość została wysłana","zatwierdzenie godzin pracy",MessageBoxButton.OK,MessageBoxImage.Information); 
        }
    }
}