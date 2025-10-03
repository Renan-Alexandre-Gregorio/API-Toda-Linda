using System.ComponentModel.DataAnnotations;

namespace API_Produtos.Models
{
    public class Categoria
    {
        public Guid CategoriaId { get; set; } 
        public string NomeCategoria { get; set; }

        // Navegação
        public ICollection<Produto> Produtos { get; set; } 
    }
}
