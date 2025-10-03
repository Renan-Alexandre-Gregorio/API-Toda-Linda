namespace API_Produtos.DTOs
{
    public class ProdutoComCategoriaDTO
    {
            public Guid Id { get; set; }
            public string Nome { get; set; }
            public decimal Preco { get; set; }
            public string CategoriaNome { get; set; }
    }
}