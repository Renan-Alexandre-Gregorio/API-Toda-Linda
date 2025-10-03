using API_Produtos.Models;

namespace API_TodaLinda.Models.InputModels
{
    public class ItemPedidoInput
    {
        public Guid ItemPedidoId { get; set; }
        public int Quantidade { get; set; }
        public decimal ValorUnitario { get; set; }
    }
}
