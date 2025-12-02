using AppExamenFinal.ViewModels;

namespace AppExamenFinal;

public partial class AgregarEstudiantePage : ContentPage
{
    public AgregarEstudiantePage(AgregarEstudianteViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
