using System.Collections.ObjectModel;
using WpfApp.Model;

namespace WpfApp.View
{
    public static class DesignTimeRoles
    {
        public static ObservableCollection<Role> List { get; } = new ObservableCollection<Role>
        {
            new Role { Id = 1, NameRole = "Директор" },
            new Role { Id = 2, NameRole = "Бухгалтер" },
            new Role { Id = 3, NameRole = "Менеджер" }
        };
    }
}
