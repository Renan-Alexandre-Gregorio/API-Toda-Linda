namespace API_TodaLinda.DTOs
{
    public class ClienteDTO
    {
        public Guid PedidoId { get; set; }
        public Guid ClienteId { get; set; }
        public DateTime DataVenda { get; set; }
        public decimal Valor { get; set; }
    }
}
