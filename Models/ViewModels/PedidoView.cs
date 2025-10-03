namespace API_TodaLinda.Models.ViewModels
{
    public class PedidoView
    {
        public Guid PedidoId { get; set; }
        public DateTime DataVenda { get; set; }
        public decimal Valor { get; set; }
    }
}
