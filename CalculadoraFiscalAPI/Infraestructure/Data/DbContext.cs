using Microsoft.EntityFrameworkCore;

namespace CalculadoraFiscalAPI.Infraestructure.Data
{
	public class FiscalDbContext : DbContext
	{
		public FiscalDbContext(DbContextOptions<FiscalDbContext> options) : base(options){ }

		//Tabela para armazenar as aliquotas
		public DbSet<ConfiguracaoTributaria> Configurações {get; set; }

		public class ConfiguracaoTributaria
		{
			public int Id {get; set; }
			public string UF {get; set; }
			public decimal AliquotaIBS {get; set; }
			public decimal AliquotaCBS {get; set; }
		}
	}
}