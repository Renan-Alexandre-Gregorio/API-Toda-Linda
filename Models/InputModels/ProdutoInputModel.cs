namespace API_Produtos.Models.InputModels
{
    public class ProdutoInputModel
    {

        public string Nome { get; set; }
        public decimal Preco { get; set; }

        public Guid CategoriaId { get; set; }


    }
}
