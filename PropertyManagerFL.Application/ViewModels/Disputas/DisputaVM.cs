namespace PropertyManagerFL.Application.ViewModels.Disputas
{
    public class DisputaVM
    {
        public int Id { get; set; }
        public string? Referencia { get; set; }
        public int Id_Fracao { get; set; }
        public int? Id_Arrendamento { get; set; }
        public int? Id_Inquilino { get; set; }
        public int? Id_Categoria { get; set; }
        public string Motivo { get; set; } = string.Empty;
        public string? Notas { get; set; }
        public DateTime DataInicio { get; set; } = DateTime.Today;
        public DateTime? DataResolucao { get; set; }
        public byte Estado { get; set; } = 1; // 1 Aberto, 2 Em negociação, 3 Em tratamento, 4 Em fase judicial, 5 Resolvido, 6 Sem resolução
        public byte? Resultado { get; set; } // 1 MantemAlugada, 2 FicouLivre
        public string? NotasFecho { get; set; }

        // read-only / display
        public string? CategoriaDescricao { get; set; }
        public string? FracaoDescricao { get; set; }
        public string? ImovelDescricao { get; set; }
        public int? Id_Imovel { get; set; }
        public string? NomeInquilino { get; set; }
        public bool EmLitigio { get; set; }
        public int AcoesPendentes { get; set; }
        public int AcoesEmAtraso { get; set; }

        public bool EstaAberto => Estado < 5;

        // Contexto de validação (não persistido): preenchido pelo UI/API a partir do
        // arrendamento e dos passos antes de validar as datas.
        public DateTime? DataInicioArrendamento { get; set; }
        public DateTime? DataPrimeiroPasso { get; set; }
        public DateTime? DataUltimoPasso { get; set; }
    }

    public class DisputaPassoVM
    {
        public int Id { get; set; }
        public int Id_Disputa { get; set; }
        public DateTime Data { get; set; } = DateTime.Today;
        public byte Tipo { get; set; } = 1;
        public string Descricao { get; set; } = string.Empty;
        public bool Anulado { get; set; }
        public string? MotivoAnulacao { get; set; }
        public DateTime? DataAnulacao { get; set; }

        // Contexto de validação (não persistido): data de início do litígio.
        public DateTime? DataInicioDisputa { get; set; }
    }

    public class LitigioCategoriaVM
    {
        public int Id { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public bool Ativa { get; set; } = true;
        public int Ordem { get; set; }
        public int EmUso { get; set; }
    }

    public class LitigioResumoVM
    {
        public int Abertos { get; set; }
        public int EmNegociacao { get; set; }
        public int EmTratamento { get; set; }
        public int EmFaseJudicial { get; set; }
        public int Resolvidos { get; set; }
        public int SemResolucao { get; set; }
        public int AcoesPendentes { get; set; }
        public int AcoesEmAtraso { get; set; }

        public int TotalAbertos => Abertos + EmNegociacao + EmTratamento + EmFaseJudicial;
    }

    public class DisputaAcaoVM
    {
        public int Id { get; set; }
        public int Id_Disputa { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public DateTime? DataLimite { get; set; }
        public byte Estado { get; set; } = 1;
        public int? Id_Passo { get; set; }
        public DateTime DataCriacao { get; set; }
        public DateTime? DataConclusao { get; set; }

        public string? PassoDescricao { get; set; }
        public bool PassoAnulado { get; set; }

        public bool EmAtraso => Estado == 1 && DataLimite.HasValue && DataLimite.Value.Date < DateTime.Today;
    }

    public class DisputaResolveResult
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
    }

    public class DisputaDocumentoVM
    {
        public int Id { get; set; }
        public int Id_Disputa { get; set; }
        public string NomeFicheiro { get; set; } = string.Empty;
        public string Caminho { get; set; } = string.Empty;
        public string? Descricao { get; set; }
        public long? Tamanho { get; set; }
        public string? Tipo { get; set; }
        public DateTime DataCriacao { get; set; }

        public string Url
        {
            get
            {
                if (string.IsNullOrWhiteSpace(Caminho))
                {
                    return $"/uploads/litigios/{Id_Disputa}/{Uri.EscapeDataString(NomeFicheiro ?? string.Empty)}";
                }

                var segments = Caminho.Replace('\\', '/').TrimStart('/').Split('/');
                return "/" + string.Join("/", segments.Select(Uri.EscapeDataString));
            }
        }
    }
}
