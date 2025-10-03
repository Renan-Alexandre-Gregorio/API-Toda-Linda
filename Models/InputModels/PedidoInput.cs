namespace API_TodaLinda.Models.InputModels
{
    public class PedidoInput
    {
        public DateTime DataVenda { get; set; }
        public decimal Valor { get; set; }

        public Guid ClienteId { get; set; }
    }
}
