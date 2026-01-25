namespace CalculadoraFiscalAPI.Domain.Models;

//Modelo para entrada de dados

public record CalculoTributoRequest
(
	string Ncm,
	decimal ValorUnitario,
	int Quantidade,
	string UfDestino,
	decimal ValorFrete = 0
);

//Modelo para o resultado final
public record ResultadoFiscal(
	decimal ValorBruto,
	decimal ValorIBS,
	decimal ValorCBS,
	decimal AliquotaEfetiva,
	decimal ValorTotal
);