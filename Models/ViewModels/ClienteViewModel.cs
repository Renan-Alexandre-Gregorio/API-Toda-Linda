namespace API_Produtos.Models.ViewModels
{
    public class ClienteViewModel
    {
        public Guid IdCliente { get; set; }
        
        public string NomeCliente { get; set; }
        public string Cpf { get; set; }
        public string Email { get; set; }
        public string Telefone { get; set; }
    }
}
