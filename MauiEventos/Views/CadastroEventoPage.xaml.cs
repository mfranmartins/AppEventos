using MauiEventos.Models;

namespace MauiEventos.Views;

public partial class CadastroEventoPage : ContentPage
{
    public Evento EventoAtual { get; set; }

    public CadastroEventoPage()
    {
        InitializeComponent();

        EventoAtual = new Evento()
        {
            DataInicio = DateTime.Now,
            DataTermino = DateTime.Now.AddDays(1)
        };

        BindingContext = EventoAtual;
    }

    private async void Cadastrar_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ResumoEventoPage(EventoAtual));
    }
}
