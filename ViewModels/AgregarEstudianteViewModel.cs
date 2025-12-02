using System.Windows.Input;
using AppExamenFinal.Models;

namespace AppExamenFinal.ViewModels
{
    public class AgregarEstudianteViewModel
    {
        private readonly MainViewModel _mainVM;

        public string Nombre { get; set; }
        public string Carrera { get; set; }
        public string Edad { get; set; }

        public ICommand GuardarCommand { get; }
        public ICommand CancelarCommand { get; }

        public AgregarEstudianteViewModel(MainViewModel mainVM)
        {
            _mainVM = mainVM;

            GuardarCommand = new Command(async () =>
            {
                _mainVM.Students.Add(new Student
                {
                    Name = "",
                    Carrer = "",
                    Age = 0
                });

            });

            CancelarCommand = new Command(async () =>
            {
                await Shell.Current.GoToAsync("..");
            });
        }
    }
}
