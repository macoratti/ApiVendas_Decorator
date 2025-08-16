using ApiVendas.Services.Abstractions;

namespace ApiVendas.Services.ImplaComDecorator;

public class LoggingDecorator : CalculadoraPrecoBaseDecorator
{
    private readonly ILogger<LoggingDecorator> _logger;

    public LoggingDecorator(ICalculadoraPrecoProduto calculadora,
                            ILogger<LoggingDecorator> logger) : base(calculadora)
    {
        _logger = logger;
    }

    public override decimal Calcular(int produtoId)
    {
        // Chama a cadeia abaixo (desconto, imposto, frete, núcleo)
        var preco = base.Calcular(produtoId);

        // Log genérico
        _logger.LogInformation("Preço final para produto {ProdutoId}: {Preco}", produtoId, preco);

        return preco;
    }
}