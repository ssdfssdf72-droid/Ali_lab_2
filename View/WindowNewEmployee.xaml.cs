using System.Linq;
using System.Windows;
using WpfApp.Model;
using WpfApp.ViewModel;

namespace WpfApp.View
{
    public partial class WindowNewEmployee : Window
    {
        public WindowNewEmployee()
        {
            InitializeComponent();
            // by default use design-time list; real binding is set by caller (PersonViewModel uses RoleViewModel)
            // We'll try to find RoleViewModel in application windows to set ItemsSource more realistically
            var roleVm = new RoleViewModel();
            CbRole.ItemsSource = roleVm.ListRole;
            CbRole.SelectedIndex = 0;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = true;
            this.Close();
        }
    }
}
