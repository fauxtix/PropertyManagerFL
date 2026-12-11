using CommonLayer.Factories;
using Dapper;
using Microsoft.Extensions.Logging;
using PropertyManagerFL.Application.Interfaces.Repositories;
using PropertyManagerFL.Core.Entities;
using PropertyManagerFL.Application.ViewModels.LookupTables;
using PropertyManagerFL.Infrastructure.Context;
using PropertyManagerFL.Infrastructure.SqLiteGenerics;
using System.Text;

namespace PropertyManagerFL.Infrastructure.Repositories
{
	public class TipoRecebimentoRepository : BaseRepository<TipoRecebimento>, ITipoRecebimentoRepository
	{
		private readonly DapperContext _context;
		private readonly ILogger<FracaoRepository> _logger;

		public TipoRecebimentoRepository(DapperContext context, ILogger<FracaoRepository> logger)
		{
			_context = context;
			_logger = logger;
		}
		public int GetID_ByDescription(string Descricao)
		{
			var query = "SELECT Id FROM TipoRecebimento WHERE Descricao = @Descricao";

			using (var connection = _context.CreateConnection())
			{
				int output = connection.ExecuteScalar<int>(query, new { Descricao });
				return output;
			}
		}

		public int GetID_ByCodigo(string codigo)
		{
			// IDs fixos dos tipos de recebimento usados pela lógica. As descrições
			// continuam editáveis sem afetar estas operações.
			return codigo?.Trim().ToUpperInvariant() switch
			{
				"PAGAMENTO_PARCIAL" => 1,
				"RENDA_EM_ATRASO" => 4,
				"PAGAMENTO_RENDA" => 11,
				"ACERTO_RENDA" => 12,
				"CAUCAO" => 14,
				_ => 0
			};
		}

		public IEnumerable<LookupTableVM> GetOutroTipoRecebimento()
		{
			StringBuilder sb = new StringBuilder();
			sb.Append("SELECT Id, Descricao FROM TipoRecebimento ");
			sb.Append("WHERE Id <> 11");

			using (var connection = _context.CreateConnection())
			{
				var list = connection.Query<LookupTableVM>(sb.ToString()).ToList();
				return list;
			}
		}
	}

}
