using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using WpfApp.Helper;
using WpfApp.Model;
using WpfApp.View;

namespace WpfApp.ViewModel
{
    public class PersonViewModel : INotifyPropertyChanged
    {
        private PersonDpo? selectedPersonDpo;
        public PersonDpo? SelectedPersonDpo
        {
            get => selectedPersonDpo;
            set { selectedPersonDpo = value; OnPropertyChanged(nameof(SelectedPersonDpo)); }
        }

        public ObservableCollection<Person> ListPerson { get; set; } = new();
        public ObservableCollection<PersonDpo> ListPersonDpo { get; set; } = new();

        public PersonViewModel()
        {
            ListPerson.Add(new Person { Id = 1, RoleId = 1, FirstName = "Иван", LastName = "Иванов", Birthday = new DateTime(1980, 2, 28) });
            ListPerson.Add(new Person { Id = 2, RoleId = 2, FirstName = "Петр", LastName = "Петров", Birthday = new DateTime(1981, 3, 20) });
            ListPerson.Add(new Person { Id = 3, RoleId = 3, FirstName = "Виктор", LastName = "Викторов", Birthday = new DateTime(1982, 4, 15) });
            ListPerson.Add(new Person { Id = 4, RoleId = 3, FirstName = "Сидор", LastName = "Сидоров", Birthday = new DateTime(1983, 5, 10) });

            ListPersonDpo = GetListPersonDpo();
        }

        public ObservableCollection<PersonDpo> GetListPersonDpo()
        {
            var roleVm = new RoleViewModel();
            foreach (var person in ListPerson)
            {
                var p = new PersonDpo();
                p = p.CopyFromPerson(person);
                // resolve role name
                var r = roleVm.ListRole.FirstOrDefault(x => x.Id == person.RoleId);
                if (r != null) p.RoleName = r.NameRole;
                ListPersonDpo.Add(p);
            }
            return ListPersonDpo;
        }

        public int MaxId()
        {
            int max = 0;
            foreach (var r in ListPerson)
                if (max < r.Id) max = r.Id;
            return max;
        }

        private RelayCommand? addPerson;
        public RelayCommand AddPerson => addPerson ??= new RelayCommand(obj =>
        {
            var wn = new WindowNewEmployee { Title = "Новый сотрудник" };
            int maxIdPerson = MaxId() + 1;
            var per = new PersonDpo { Id = maxIdPerson, Birthday = DateTime.Now };
            wn.DataContext = per;
            if (wn.ShowDialog() == true)
            {
              
                var r = (Role?)wn.CbRole.SelectedItem;
                if (r != null) per.RoleName = r.NameRole;
                ListPersonDpo.Add(per);

                
                var p = new Person();
                p.CopyFromPersonDPO(per);
                p.Id = per.Id;
                ListPerson.Add(p);
            }
        }, obj => true);

        private RelayCommand? editPerson;
        public RelayCommand EditPerson => editPerson ??= new RelayCommand(obj =>
        {
            var wn = new WindowNewEmployee { Title = "Редактирование данных сотрудника" };
            if (SelectedPersonDpo == null) return;
            var personDpo = SelectedPersonDpo;
            var temp = personDpo.ShallowCopy();
            wn.DataContext = temp;
            if (wn.ShowDialog() == true)
            {
               
                var r = (Role?)wn.CbRole.SelectedItem;
                if (r != null) personDpo.RoleName = r.NameRole;
                personDpo.FirstName = temp.FirstName;
                personDpo.LastName = temp.LastName;
                personDpo.Birthday = temp.Birthday;

                
                var p = ListPerson.FirstOrDefault(x => x.Id == personDpo.Id);
                if (p != null)
                {
                    p.FirstName = personDpo.FirstName;
                    p.LastName = personDpo.LastName;
                    p.Birthday = personDpo.Birthday;
                }
            }
        }, obj => SelectedPersonDpo != null && ListPersonDpo.Count > 0);

        private RelayCommand? deletePerson;
        public RelayCommand DeletePerson => deletePerson ??= new RelayCommand(obj =>
        {
            if (SelectedPersonDpo == null) return;
            var person = SelectedPersonDpo;
            var result = System.Windows.MessageBox.Show($"Удалить данные по сотруднику:\n{person.LastName} {person.FirstName}", "Предупреждение", System.Windows.MessageBoxButton.OKCancel, System.Windows.MessageBoxImage.Warning);
            if (result == System.Windows.MessageBoxResult.OK)
            {
                ListPersonDpo.Remove(person);
                var per = ListPerson.FirstOrDefault(x => x.Id == person.Id);
                if (per != null) ListPerson.Remove(per);
            }
        }, obj => SelectedPersonDpo != null && ListPersonDpo.Count > 0);

        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string? propName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
    }
}
