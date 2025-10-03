using API_Produtos.Models;

namespace API_TodaLinda.Models
{
    public class Pedido
    {
        public Guid PedidoId { get; set; }

        ////////
        public Guid ClienteId { get; set; }
        public Cliente Cliente { get; set; }
        ////////
        public DateTime DataVenda { get; set; }
        public decimal Valor { get; set; }

        public ICollection<ItensPedido> ItemPedidosPedid { get; set; }
    }
}
