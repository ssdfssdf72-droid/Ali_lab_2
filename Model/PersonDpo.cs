using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace WpfApp.Model
{
    public class PersonDpo : INotifyPropertyChanged
    {
        public int Id { get; set; }

        private string? _roleName;
        public string? RoleName
        {
            get => _roleName;
            set { _roleName = value; OnPropertyChanged(nameof(RoleName)); }
        }

        private string? firstName;
        public string? FirstName
        {
            get => firstName;
            set { firstName = value; OnPropertyChanged(nameof(FirstName)); }
        }

        private string? lastName;
        public string? LastName
        {
            get => lastName;
            set { lastName = value; OnPropertyChanged(nameof(LastName)); }
        }

        private DateTime birthday;
        public DateTime Birthday
        {
            get => birthday;
            set { birthday = value; OnPropertyChanged(nameof(Birthday)); }
        }

        public PersonDpo() { }

        public PersonDpo(int id, string roleName, string firstName, string lastName, DateTime birthday)
        {
            Id = id;
            RoleName = roleName;
            FirstName = firstName;
            LastName = lastName;
            Birthday = birthday;
        }

        public PersonDpo ShallowCopy() => (PersonDpo)this.MemberwiseClone();

        public PersonDpo CopyFromPerson(Person person)
        {
            var perDpo = new PersonDpo();
            // Role name resolution done in ViewModel; set placeholder
            perDpo.Id = person.Id;
            perDpo.FirstName = person.FirstName;
            perDpo.LastName = person.LastName;
            perDpo.Birthday = person.Birthday;
            return perDpo;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string? propName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
    }
}
