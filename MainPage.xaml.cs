using AppExamenFinal.ViewModels;

namespace AppExamenFinal;

public partial class MainPage : ContentPage
{
    public MainPage(MainViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
