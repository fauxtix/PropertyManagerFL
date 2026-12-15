namespace PropertyManagerFL.Core.Entities
{
    public class Disputa
    {
        public int Id { get; set; }
        public string? Referencia { get; set; }
        public int Id_Fracao { get; set; }
        public int? Id_Arrendamento { get; set; }
        public int? Id_Inquilino { get; set; }
        public int? Id_Categoria { get; set; }
        public string Motivo { get; set; } = string.Empty;
        public string? Notas { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime? DataResolucao { get; set; }
        public byte Estado { get; set; } // 1 Aberto, 2 Em negociação, 3 Em tratamento, 4 Em fase judicial, 5 Resolvido, 6 Sem resolução
        public byte? Resultado { get; set; } // 1 MantemAlugada, 2 FicouLivre
        public string? NotasFecho { get; set; }

        // read/display (populated by SPs)
        public string? CategoriaDescricao { get; set; }
        public string? FracaoDescricao { get; set; }
        public string? ImovelDescricao { get; set; }
        public int? Id_Imovel { get; set; }
        public string? NomeInquilino { get; set; }
        public bool EmLitigio { get; set; }
        public int AcoesPendentes { get; set; }
        public int AcoesEmAtraso { get; set; }
    }

    public class DisputaPasso
    {
        public int Id { get; set; }
        public int Id_Disputa { get; set; }
        public DateTime Data { get; set; }
        public byte Tipo { get; set; } = 1; // 1 Nota, 2 Comunicação, 3 Tribunal, 4 Pagamento, 5 Outro
        public string Descricao { get; set; } = string.Empty;
        public bool Anulado { get; set; }
        public string? MotivoAnulacao { get; set; }
        public DateTime? DataAnulacao { get; set; }
    }

    public class LitigioCategoria
    {
        public int Id { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public bool Ativa { get; set; } = true;
        public int Ordem { get; set; }
        public int EmUso { get; set; }
    }

    public class LitigioResumo
    {
        public int Abertos { get; set; }
        public int EmNegociacao { get; set; }
        public int EmTratamento { get; set; }
        public int EmFaseJudicial { get; set; }
        public int Resolvidos { get; set; }
        public int SemResolucao { get; set; }
        public int AcoesPendentes { get; set; }
        public int AcoesEmAtraso { get; set; }
    }

    public class DisputaAcao
    {
        public int Id { get; set; }
        public int Id_Disputa { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public DateTime? DataLimite { get; set; }
        public byte Estado { get; set; } = 1; // 1 pendente, 2 concluída, 3 cancelada
        public int? Id_Passo { get; set; }
        public DateTime DataCriacao { get; set; }
        public DateTime? DataConclusao { get; set; }

        public string? PassoDescricao { get; set; }
        public bool PassoAnulado { get; set; }
    }

    public class DisputaDocumento
    {
        public int Id { get; set; }
        public int Id_Disputa { get; set; }
        public string NomeFicheiro { get; set; } = string.Empty;
        public string Caminho { get; set; } = string.Empty;
        public string? Descricao { get; set; }
        public long? Tamanho { get; set; }
        public string? Tipo { get; set; }
        public DateTime DataCriacao { get; set; }
    }
}
