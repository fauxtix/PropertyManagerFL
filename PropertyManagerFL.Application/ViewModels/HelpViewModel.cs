namespace PropertyManagerFL.Application.ViewModels
{
    public class HelpViewModel
    {
        public int Id { get; set; }
        public string NomeForm { get; set; } = default!;
        public string TextoAjuda { get; set; } = default!;
        public string TituloProjeto { get; set; } = default!;
        public int Id_Projeto { get; set; }
        public string NomeProjeto { get; set; } = default!;
        public string? DescricaoProjeto { get; set; } = default!;
    }
}
