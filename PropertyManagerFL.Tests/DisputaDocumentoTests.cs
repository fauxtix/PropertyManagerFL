using PropertyManagerFL.Application.ViewModels.Disputas;

namespace PropertyManagerFL.Tests;

/// <summary>
/// URLs de documentos de litígio: o nome do ficheiro tem de ser codificado para que
/// espaços/acentos não quebrem o visualizador de PDF (UriFormatException).
/// </summary>
public class DisputaDocumentoTests
{
    [Fact]
    public void Url_encodes_spaces_in_stored_path()
    {
        var doc = new DisputaDocumentoVM
        {
            Id_Disputa = 5,
            NomeFicheiro = "Carta registada.pdf",
            Caminho = "uploads/litigios/5/Carta registada.pdf"
        };

        Assert.Equal("/uploads/litigios/5/Carta%20registada.pdf", doc.Url);
        Assert.True(Uri.TryCreate(new Uri("https://localhost:7181/"), doc.Url, out _));
    }

    [Fact]
    public void Url_encodes_fallback_path_and_backslashes()
    {
        var doc = new DisputaDocumentoVM
        {
            Id_Disputa = 7,
            NomeFicheiro = "Ação.pdf",
            Caminho = string.Empty
        };

        Assert.Equal("/uploads/litigios/7/A%C3%A7%C3%A3o.pdf", doc.Url);

        doc.Caminho = "uploads\\litigios\\7\\Ação.pdf";
        Assert.Equal("/uploads/litigios/7/A%C3%A7%C3%A3o.pdf", doc.Url);
    }
}
