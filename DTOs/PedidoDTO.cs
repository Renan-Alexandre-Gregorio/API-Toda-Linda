namespace API_TodaLinda.DTOs
{
    public class PedidoDTO
    {
        public Guid PedidoId { get; set; }
        public string ClienteNome { get; set; }
        public DateTime DataVenda { get; set; }
        public decimal Valor { get; set; }
    }
}
