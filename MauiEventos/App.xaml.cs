using Microsoft.Maui.Controls;
using MauiEventos.Views;

namespace MauiEventos;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

        // .NET 9 avisa que MainPage está obsoleto, mas funciona
        MainPage = new NavigationPage(new CadastroEventoPage());
    }
}
