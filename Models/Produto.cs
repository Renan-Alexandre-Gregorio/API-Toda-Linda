using API_Produtos.Models.InputModels;
using API_TodaLinda.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Text.Json.Serialization;

namespace API_Produtos.Models
{
    public class Produto
    {
        public Guid ProdutoId { get; set; }
        public string Nome { get; set; }
        public decimal Preco { get; set; }

        // Chave estrangeira
        public Guid CategoriaId { get; set; }
        public Categoria Categoria { get; set; }

        public ICollection<ItensPedido> ItensPedidosProd { get; set; }

    }
}
