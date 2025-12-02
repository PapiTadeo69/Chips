using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using AppExamenFinal.Models;

namespace AppExamenFinal.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<Student> Students { get; } = new();

        public ICommand IrAgregarCommand { get; }

        public MainViewModel()
        {
            Students.Add(new Student { Name = "Ana López", Age = 20, Carrer = "Ingeniería" });
            Students.Add(new Student { Name = "Carlos Pérez", Age = 22, Carrer = "Sistemas" });
            Students.Add(new Student { Name = "María Ruiz", Age = 19, Carrer = "Diseño" });

            IrAgregarCommand = new Command(async () =>
            {
                await Shell.Current.GoToAsync(nameof(AgregarEstudiantePage));
            });
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        void OnPropertyChanged([CallerMemberName] string name = "")
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
