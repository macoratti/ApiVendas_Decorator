namespace ApiVendas.Services.Abstractions;

public interface ICalculadoraPrecoProduto
{
    decimal Calcular(int produtoId);
}
