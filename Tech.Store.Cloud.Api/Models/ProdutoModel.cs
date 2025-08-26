namespace Tech.Store.Cloud.Api.Models;

public class ProdutoModel
{
    public int Id { get; set; }
    public string Nome { get; set; }
    public string Marca { get; set; }
    public string Modelo { get; set; }
    public decimal PrecoCompra { get; set; }
    public decimal PrecoVenda { get; set; }
    public string Descricao { get; set; }
}