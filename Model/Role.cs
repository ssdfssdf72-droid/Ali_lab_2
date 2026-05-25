using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace WpfApp.Model
{
    public class Role : INotifyPropertyChanged
    {
        public int Id { get; set; }

        private string? nameRole;
        public string? NameRole
        {
            get => nameRole;
            set
            {
                nameRole = value;
                OnPropertyChanged(nameof(NameRole));
            }
        }

        public Role() { }
        public Role(int id, string nameRole)
        {
            Id = id;
            NameRole = nameRole;
        }

        public Role ShallowCopy() => (Role)this.MemberwiseClone();

        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string? propName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
    }
}
