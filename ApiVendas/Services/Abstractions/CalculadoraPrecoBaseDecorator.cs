namespace ApiVendas.Services.Abstractions;

public abstract class CalculadoraPrecoBaseDecorator(
       ICalculadoraPrecoProduto calculadora) : ICalculadoraPrecoProduto
{
    public virtual decimal Calcular(int produtoId)
    {
        return calculadora.Calcular(produtoId);
    }
}