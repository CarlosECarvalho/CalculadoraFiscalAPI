using CalculadoraFiscalAPI.Domain.Models;

namespace CalculadoraFiscalAPI.Application.Services
{
	public class CalculadoraFiscalService
	{
		public ResultadoFiscal Calcular(CalculoTributoRequest request)
		{
			var baseCalculo = (request.ValorUnitario * request.Quantidade) + request.ValorFrete;

			//Exemplo de aliquotas da Reforma Tributaria
			decimal aliquotaIBS = 0.1m; // Imposto sobre Bens e Servicos
			decimal aliquotaCBS = 0.9m; // Contribuicao sobre Bens e Servicos

			var valorIBS = baseCalculo * aliquotaIBS;
			var valorCBS = baseCalculo * aliquotaCBS;

			return new ResultadoFiscal ( baseCalculo, valorIBS, valorCBS, (aliquotaIBS + aliquotaCBS) * 100, (baseCalculo + valorIBS + valorCBS) );
		}
	}

}