using System.Windows;

namespace WpfApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void OpenRoles_Click(object sender, RoutedEventArgs e)
        {
            var w = new View.WindowRole();
            w.ShowDialog();
        }

        private void OpenEmployees_Click(object sender, RoutedEventArgs e)
        {
            var w = new View.WindowEmployee();
            w.ShowDialog();
        }
    }
}
