namespace API_TodaLinda.DTOs
{
    public class ItemPedidosDTO
    {
        public Guid PedidoId { get; set; }

        public string ProdutoNome {get; set;}
        public Guid ProdutoId { get; set; }

        public int Quantidade { get; set; }
        public decimal ValorUnitario { get; set; }
    }
}
