using API_TodaLinda.Models;
using System.ComponentModel.DataAnnotations;

namespace API_Produtos.Models
{
    public class Cliente
    {
        public Guid ClienteId { get; set; }

        public string NomeCliente { get; set; }
        public string Cpf { get; set; }
        public string Email { get; set; }
        public string Telefone { get; set; }


        public ICollection<Pedido> Pedidos { get; set; }
    }
}
