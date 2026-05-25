using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using WpfApp.Helper;
using WpfApp.Model;
using WpfApp.View;

namespace WpfApp.ViewModel
{
    public class RoleViewModel : INotifyPropertyChanged
    {
        private Role? selectedRole;
        public Role? SelectedRole
        {
            get => selectedRole;
            set
            {
                selectedRole = value;
                OnPropertyChanged(nameof(SelectedRole));
                // Notify command system
                // No direct Call: we rely on CommandManager.RequerySuggested
            }
        }

        public ObservableCollection<Role> ListRole { get; set; } = new();

        public RoleViewModel()
        {
            ListRole.Add(new Role { Id = 1, NameRole = "Директор" });
            ListRole.Add(new Role { Id = 2, NameRole = "Бухгалтер" });
            ListRole.Add(new Role { Id = 3, NameRole = "Менеджер" });
        }

        public int MaxId()
        {
            int max = 0;
            foreach (var r in ListRole)
                if (max < r.Id) max = r.Id;
            return max;
        }

        private RelayCommand? addRole;
        public RelayCommand AddRole => addRole ??= new RelayCommand(obj =>
        {
            var wn = new WindowNewRole { Title = "Новая должность" };
            int maxIdRole = MaxId() + 1;
            var role = new Role { Id = maxIdRole };
            wn.DataContext = role;
            if (wn.ShowDialog() == true)
            {
                ListRole.Add(role);
            }
            SelectedRole = role;
        });

        private RelayCommand? editRole;
        public RelayCommand EditRole => editRole ??= new RelayCommand(obj =>
        {
            var wn = new WindowNewRole { Title = "Редактирование должности" };
            if (SelectedRole == null) return;
            var role = SelectedRole;
            var tempRole = role.ShallowCopy();
            wn.DataContext = tempRole;
            if (wn.ShowDialog() == true)
            {
                role.NameRole = tempRole.NameRole;
            }
        }, obj => SelectedRole != null && ListRole.Count > 0);

        private RelayCommand? deleteRole;
        public RelayCommand DeleteRole => deleteRole ??= new RelayCommand(obj =>
        {
            if (SelectedRole == null) return;
            var role = SelectedRole;
            var result = MessageBox.Show($"Удалить данные по должности: {role.NameRole}", "Предупреждение", MessageBoxButton.OKCancel, MessageBoxImage.Warning);
            if (result == MessageBoxResult.OK)
            {
                ListRole.Remove(role);
            }
        }, obj => SelectedRole != null && ListRole.Count > 0);

        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string? propName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
    }
}
