namespace MauiEventos.Models
{
    public class Evento
    {
        // Inicializando propriedades não anuláveis para evitar warnings CS8618
        public string Nome { get; set; } = string.Empty;
        public DateTime DataInicio { get; set; }
        public DateTime DataTermino { get; set; }
        public int NumeroParticipantes { get; set; }
        public string Local { get; set; } = string.Empty;
        public double CustoPorParticipante { get; set; }

        // Duração calculada
        public TimeSpan Duracao => DataTermino - DataInicio;

        // Custo total calculado
        public double CustoTotal => NumeroParticipantes * CustoPorParticipante;
    }
}
