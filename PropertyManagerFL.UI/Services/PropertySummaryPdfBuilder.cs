using System.Globalization;
using System.Text;
using Microsoft.Extensions.Localization;
using PropertyManagerFL.Application.ViewModels.Fracoes;
using PropertyManagerFL.Application.ViewModels.Imoveis;
using Syncfusion.Drawing;
using Syncfusion.Pdf;
using Syncfusion.Pdf.Graphics;

namespace PropertyManagerFL.UI.Services
{
    /// <summary>
    /// Constrói o PDF "Resumo do Imóvel" com uma ficha detalhada por fração.
    /// O export da grid do Syncfusion só suporta tabela e obriga a converter os
    /// registos para o TValue da grid; aqui desenhamos o documento diretamente.
    /// </summary>
    public static class PropertySummaryPdfBuilder
    {
        private const float PageWidth = 595.28f;
        private const float PageHeight = 841.89f;
        private const float MarginLeft = 40f;
        private const float MarginRight = 40f;
        private const float MarginTop = 40f;
        private const float MarginBottom = 50f;
        private const float UsableWidth = PageWidth - MarginLeft - MarginRight;
        private const float ContentBottom = PageHeight - MarginBottom;

        private const float CardPaddingX = 10f;
        private const float CardPaddingTop = 8f;
        private const float CardPaddingBottom = 8f;
        private const float CardTitleLineHeight = 14f;
        private const float BodyLineHeight = 11.5f;
        private const float ParagraphGap = 3f;
        private const float CardGap = 10f;

        public static byte[] Build(ImovelVM property, IReadOnlyList<FracaoVM> units, string? photoPath, IStringLocalizer L)
        {
            using var document = new PdfDocument();
            document.PageSettings.Size = PdfPageSize.A4;
            document.PageSettings.Orientation = PdfPageOrientation.Portrait;
            document.PageSettings.Margins = new PdfMargins { Left = 0, Top = 0, Right = 0, Bottom = 0 };

            // Helvetica standard não inclui o símbolo € em todas as encodings; usa Arial
            // (TrueType) quando disponível, com fallback para Helvetica.
            string fontsFolder = Environment.GetFolderPath(Environment.SpecialFolder.Fonts);
            string regularFontPath = Path.Combine(fontsFolder, "arial.ttf");
            string boldFontPath = Path.Combine(fontsFolder, "arialbd.ttf");
            bool hasRegularFont = !string.IsNullOrEmpty(fontsFolder) && File.Exists(regularFontPath);
            bool hasBoldFont = !string.IsNullOrEmpty(fontsFolder) && File.Exists(boldFontPath);

            PdfFont MakeFont(float size, bool bold)
            {
                if (bold && hasBoldFont)
                {
                    return new PdfTrueTypeFont(boldFontPath, size, PdfFontStyle.Bold);
                }
                if (!bold && hasRegularFont)
                {
                    return new PdfTrueTypeFont(regularFontPath, size);
                }
                return new PdfStandardFont(PdfFontFamily.Helvetica, size, bold ? PdfFontStyle.Bold : PdfFontStyle.Regular);
            }

            PdfFont titleFont = MakeFont(18f, true);
            PdfFont sectionFont = MakeFont(12f, true);
            PdfFont cardTitleFont = MakeFont(11f, true);
            PdfFont labelFont = MakeFont(7.5f, true);
            PdfFont valueFont = MakeFont(9.5f, false);
            PdfFont bodyFont = MakeFont(8.5f, false);
            PdfFont statusFont = MakeFont(8.5f, true);
            PdfFont companyFont = MakeFont(8f, false);
            PdfFont companyFontBold = MakeFont(10f, true);
            PdfFont smallFont = MakeFont(8f, false);
            PdfFont smallBoldFont = MakeFont(9f, true);
            PdfFont footerFont = MakeFont(7.5f, false);

            PdfBrush black = new PdfSolidBrush(new PdfColor((byte)30, (byte)30, (byte)30));
            PdfBrush muted = new PdfSolidBrush(new PdfColor((byte)120, (byte)120, (byte)120));
            PdfBrush accent = new PdfSolidBrush(new PdfColor((byte)198, (byte)120, (byte)120));
            PdfBrush headerFill = new PdfSolidBrush(new PdfColor((byte)248, (byte)246, (byte)246));

            PdfPen borderPen = new PdfPen(new PdfColor((byte)208, (byte)208, (byte)208), 0.75f);
            PdfPen lightPen = new PdfPen(new PdfColor((byte)220, (byte)220, (byte)220), 0.75f);
            PdfPen photoBorderPen = new PdfPen(new PdfColor((byte)225, (byte)225, (byte)225), 0.75f);
            PdfPen separatorPen = new PdfPen(new PdfColor((byte)225, (byte)225, (byte)225), 0.75f);
            PdfPen footerPen = new PdfPen(new PdfColor((byte)225, (byte)225, (byte)225), 0.5f);

            string emissionDate = DateTime.Now.ToString("d", CultureInfo.CurrentCulture);
            string emitidaEmLabel = L["TituloEmitidaEm"];

            string lblTipo = L["TituloTipoPropriedade"];
            string lblTipologia = L["TituloTipologia"];
            string lblAndar = L["TituloAndar"];
            string lblLado = L["TituloLado"];
            string lblRenda = L["TituloRenda"];
            string lblAreaPrivativa = L["TituloAreaPrivativa"];
            string lblAreaDependente = L["TituloAreaDependente"];
            string lblCasasBanho = L["TituloCasasBanho"];
            string lblComodidades = L["TituloComodidades"];
            string lblCertificacao = L["TituloCertificacaoEnergetica"];
            string lblConservacao = L["TituloEstadoConservacao"];
            string lblMatriz = L["TituloArtigoMatricial"];
            string lblLicenca = L["mf-LicencaHabitacao"];
            string lblNotas = L["TituloNotas"];
            string lblEmLitigio = L["EmLitigio"];
            string lblSemFracoes = L["SemFracoes"];

            string lblSim = L["Sim"];
            string lblNao = L["Nao"];

            PdfPage page = null!;
            PdfGraphics g = null!;
            int pageNumber = 0;
            float y = 0f;

            void DrawFooter(PdfGraphics graphics, int number)
            {
                float footerLineY = PageHeight - 34f;
                float footerTextY = PageHeight - 28f;
                graphics.DrawLine(footerPen, MarginLeft, footerLineY, PageWidth - MarginRight, footerLineY);
                graphics.DrawString(string.Format(CultureInfo.CurrentCulture, L["PdfEmissaoRodape"].Value, emissionDate), footerFont, muted, MarginLeft, footerTextY);
                string numberText = number.ToString(CultureInfo.CurrentCulture);
                float numberWidth = footerFont.MeasureString(numberText).Width;
                graphics.DrawString(numberText, footerFont, muted, PageWidth - MarginRight - numberWidth, footerTextY);
            }

            void AddPage(bool firstPage)
            {
                page = document.Pages.Add();
                pageNumber++;
                g = page.Graphics;
                DrawFooter(g, pageNumber);
                if (!firstPage)
                {
                    string propTitle = string.IsNullOrWhiteSpace(property.Descricao) ? string.Empty : property.Descricao!.Trim();
                    g.DrawString(propTitle, smallBoldFont, black, MarginLeft, MarginTop);
                    string runningTitle = L["PdfResumoImovelTitulo"];
                    float rw = smallFont.MeasureString(runningTitle).Width;
                    g.DrawString(runningTitle, smallFont, muted, PageWidth - MarginRight - rw, MarginTop + 1f);
                    g.DrawLine(lightPen, MarginLeft, MarginTop + 16f, PageWidth - MarginRight, MarginTop + 16f);
                    y = MarginTop + 26f;
                }
                else
                {
                    y = MarginTop;
                }
            }

            float DrawPropertyHeader(PdfGraphics graphics, float startY)
            {
                float curY = startY;
                graphics.DrawString(L["PdfResumoImovelTitulo"], titleFont, black,
                    new RectangleF(MarginLeft, curY, UsableWidth, 28f),
                    new PdfStringFormat { Alignment = PdfTextAlignment.Center });
                curY += 34f;

                // Foto + dados da empresa
                float photoW = 170f;
                float photoH = 120f;
                var photoBox = new RectangleF(MarginLeft, curY, photoW, photoH);
                graphics.DrawRectangle(photoBorderPen, photoBox);
                if (!string.IsNullOrWhiteSpace(photoPath) && File.Exists(photoPath))
                {
                    try
                    {
                        using var imgStream = new FileStream(photoPath, FileMode.Open, FileAccess.Read);
                        PdfBitmap bitmap = new PdfBitmap(imgStream);
                        float bw = bitmap.Width;
                        float bh = bitmap.Height;
                        if (bw > 0 && bh > 0)
                        {
                            float scale = Math.Min(photoW / bw, photoH / bh);
                            float drawW = bw * scale;
                            float drawH = bh * scale;
                            float px = photoBox.X + (photoW - drawW) / 2f;
                            float py = photoBox.Y + (photoH - drawH) / 2f;
                            graphics.DrawImage(bitmap, new RectangleF(px, py, drawW, drawH));
                        }
                    }
                    catch
                    {
                        // Foto inválida/ilegível: mantém apenas o espaço reservado.
                    }
                }

                float companyY = curY + photoH + 10f;
                graphics.DrawString("FL Soft Systems", companyFontBold, accent, MarginLeft, companyY);
                companyY += 13f;
                graphics.DrawString("Rua José Joaquim Marques, 999 9 E", companyFont, black, MarginLeft, companyY);
                companyY += 11f;
                graphics.DrawString("Tel +351 937 111 222", companyFont, black, MarginLeft, companyY);
                companyY += 11f;
                graphics.DrawString("Montijo - Portugal", companyFont, black, MarginLeft, companyY);
                companyY += 11f;
                float leftBottom = companyY;

                // Dados do imóvel: duas colunas
                float col1X = 230f;
                float col2X = 415f;
                float col1W = 175f;
                float col2W = PageWidth - MarginRight - col2X;
                float infoY = curY;

                string ValueOrDash(string? value) => string.IsNullOrWhiteSpace(value) ? "—" : value!.Trim();

                var infoRows = new List<((string Label, string Value) Left, (string Label, string Value) Right)>
                {
                    ((L["Descrição"], ValueOrDash(property.Descricao)), (L["TituloAnoConstrucao"], ValueOrDash(property.AnoConstrucao))),
                    ((L["TituloMorada"], ValueOrDash(property.Morada)), (L["TituloPorta"], ValueOrDash(property.Numero))),
                    ((L["TituloFreguesia"], ValueOrDash(property.FreguesiaImovel)), (L["TituloConcelho"], ValueOrDash(property.ConcelhoImovel))),
                    ((L["TituloElevador"], property.Elevador ? lblSim : lblNao), (L["TituloEstadoConservacao"], ValueOrDash(property.EstadoConservacao)))
                };

                foreach (var row in infoRows)
                {
                    float labelY = infoY;
                    graphics.DrawString(row.Left.Label, labelFont, accent, col1X, labelY);
                    graphics.DrawString(row.Right.Label, labelFont, accent, col2X, labelY);
                    float valueY = labelY + 10f;
                    float leftEnd = DrawWrapped(graphics, row.Left.Value, valueFont, black, col1X, valueY, col1W, 12f);
                    float rightEnd = DrawWrapped(graphics, row.Right.Value, valueFont, black, col2X, valueY, col2W, 12f);
                    infoY = Math.Max(leftEnd, rightEnd) + 6f;
                }

                return Math.Max(leftBottom, infoY);
            }

            string JoinParts(params (string Label, string? Value)[] parts)
                => string.Join(" · ", parts
                    .Where(p => !string.IsNullOrWhiteSpace(p.Value))
                    .Select(p => $"{p.Label}: {p.Value!.Trim()}"));

            AddPage(true);

            float headerBottom = DrawPropertyHeader(g, y);
            y = headerBottom + 6f;
            g.DrawLine(lightPen, MarginLeft, y, PageWidth - MarginRight, y);
            y += 10f;
            g.DrawString(L["TituloFracoes"], sectionFont, black, MarginLeft, y);
            y += 18f;

            if (units.Count == 0)
            {
                g.DrawString(lblSemFracoes, bodyFont, muted, MarginLeft, y);
                y += 16f;
            }

            foreach (var unit in units)
            {
                string statusText = unit.SituacaoFracao?.Trim() ?? string.Empty;
                if (unit.EmLitigio)
                {
                    statusText = string.IsNullOrEmpty(statusText)
                        ? lblEmLitigio
                        : $"{statusText} · {lblEmLitigio}";
                }

                var amenities = new List<string>();
                if (unit.GasCanalizado) amenities.Add(L["TituloGasCanalizado"]);
                if (unit.Varanda) amenities.Add(L["TituloVaranda"]);
                if (unit.Terraco) amenities.Add(L["TituloTerraco"]);
                if (unit.Garagem) amenities.Add(L["TituloGaragem"]);
                if (unit.Arrecadacao) amenities.Add(L["TituloArrecadacao"]);
                if (unit.CozinhaEquipada) amenities.Add(L["TituloCozinhaEquipada"]);
                if (unit.LugarEstacionamento) amenities.Add(L["TituloEstacionamento"]);

                string? certDate = HasDate(unit.DataEmissaoCertificadoEnergetico)
                    ? unit.DataEmissaoCertificadoEnergetico.ToString("d", CultureInfo.CurrentCulture)
                    : null;
                string? certText = string.IsNullOrWhiteSpace(unit.CertificadoEnergetico)
                    ? null
                    : certDate is null
                        ? unit.CertificadoEnergetico!.Trim()
                        : $"{unit.CertificadoEnergetico!.Trim()} ({emitidaEmLabel} {certDate})";

                string? licenseDate = HasDate(unit.DataEmissaoLicencaHabitacao)
                    ? unit.DataEmissaoLicencaHabitacao.ToString("d", CultureInfo.CurrentCulture)
                    : null;
                string? licenseText = string.IsNullOrWhiteSpace(unit.LicencaHabitacao)
                    ? null
                    : licenseDate is null
                        ? unit.LicencaHabitacao!.Trim()
                        : $"{unit.LicencaHabitacao!.Trim()} ({emitidaEmLabel} {licenseDate})";

                var paragraphs = new List<string>();

                string identification = JoinParts(
                    (lblTipo, unit.TipoPropriedade),
                    (lblTipologia, unit.TipologiaFracao),
                    (lblAndar, unit.Andar),
                    (lblLado, unit.Lado));
                if (!string.IsNullOrWhiteSpace(identification))
                {
                    paragraphs.Add(identification);
                }

                paragraphs.Add(JoinParts(
                    (lblRenda, FormatMoney(unit.ValorRenda)),
                    (lblAreaPrivativa, FormatArea(unit.AreaBrutaPrivativa)),
                    (lblAreaDependente, FormatArea(unit.AreaBrutaDependente)),
                    (lblCasasBanho, unit.CasasBanho.ToString(CultureInfo.CurrentCulture))));

                paragraphs.Add($"{lblComodidades}: {(amenities.Count == 0 ? "—" : string.Join(" · ", amenities))}");

                if (!string.IsNullOrWhiteSpace(certText) || !string.IsNullOrWhiteSpace(unit.EstadoConservacao))
                {
                    paragraphs.Add(JoinParts(
                        (lblCertificacao, certText),
                        (lblConservacao, unit.EstadoConservacao)));
                }

                if (!string.IsNullOrWhiteSpace(unit.Matriz) || !string.IsNullOrWhiteSpace(licenseText))
                {
                    paragraphs.Add(JoinParts(
                        (lblMatriz, unit.Matriz),
                        (lblLicenca, licenseText)));
                }

                if (!string.IsNullOrWhiteSpace(unit.Notas))
                {
                    paragraphs.Add($"{lblNotas}: {unit.Notas!.Trim()}");
                }

                float innerX = MarginLeft + CardPaddingX;
                float innerW = UsableWidth - CardPaddingX * 2f;
                string titleText = string.IsNullOrWhiteSpace(unit.Descricao) ? "—" : unit.Descricao!.Trim();
                float statusWidth = string.IsNullOrEmpty(statusText)
                    ? 0f
                    : statusFont.MeasureString(statusText).Width + 14f;
                float titleMaxWidth = Math.Max(180f, innerW - statusWidth);
                var titleLines = WrapText(cardTitleFont, titleText, titleMaxWidth);
                float titleHeight = titleLines.Count * CardTitleLineHeight;

                var wrappedParagraphs = paragraphs
                    .Select(p => WrapText(bodyFont, p, innerW))
                    .ToList();
                float detailsHeight = wrappedParagraphs.Sum(lines => lines.Count * BodyLineHeight)
                    + Math.Max(0, wrappedParagraphs.Count - 1) * ParagraphGap;
                float cardHeight = CardPaddingTop + titleHeight + 3f + 5f + detailsHeight + CardPaddingBottom;

                if (y + cardHeight > ContentBottom)
                {
                    AddPage(false);
                }

                float cardTop = y;
                float headerBlockHeight = CardPaddingTop + titleHeight + 3f;

                g.DrawRectangle(headerFill, new RectangleF(MarginLeft + 0.5f, cardTop + 0.5f, UsableWidth - 1f, headerBlockHeight));
                g.DrawRectangle(borderPen, new RectangleF(MarginLeft, cardTop, UsableWidth, cardHeight));

                float titleY = cardTop + CardPaddingTop;
                foreach (var titleLine in titleLines)
                {
                    g.DrawString(titleLine, cardTitleFont, black, innerX, titleY);
                    titleY += CardTitleLineHeight;
                }

                if (!string.IsNullOrEmpty(statusText))
                {
                    PdfBrush statusBrush = new PdfSolidBrush(GetStatusColor(unit));
                    float statusW = statusFont.MeasureString(statusText).Width;
                    g.DrawString(statusText, statusFont, statusBrush,
                        MarginLeft + UsableWidth - CardPaddingX - statusW,
                        cardTop + CardPaddingTop + 1.5f);
                }

                float separatorY = cardTop + CardPaddingTop + titleHeight + 3f;
                g.DrawLine(separatorPen, innerX, separatorY, MarginLeft + UsableWidth - CardPaddingX, separatorY);

                float bodyY = separatorY + 5f;
                for (int i = 0; i < wrappedParagraphs.Count; i++)
                {
                    foreach (var line in wrappedParagraphs[i])
                    {
                        g.DrawString(line, bodyFont, black, innerX, bodyY);
                        bodyY += BodyLineHeight;
                    }
                    if (i < wrappedParagraphs.Count - 1)
                    {
                        bodyY += ParagraphGap;
                    }
                }

                y = cardTop + cardHeight + CardGap;
            }

            using var ms = new MemoryStream();
            document.Save(ms);
            return ms.ToArray();
        }

        private static PdfColor GetStatusColor(FracaoVM unit)
        {
            if (unit.EmLitigio)
            {
                return new PdfColor((byte)198, (byte)40, (byte)40);
            }

            return unit.Situacao switch
            {
                1 => new PdfColor((byte)46, (byte)125, (byte)50),   // Alugada
                2 => new PdfColor((byte)2, (byte)119, (byte)189),   // Livre
                3 => new PdfColor((byte)178, (byte)106, (byte)0),   // Reservada
                5 => new PdfColor((byte)198, (byte)40, (byte)40),   // Em contencioso
                _ => new PdfColor((byte)110, (byte)110, (byte)110)
            };
        }

        private static string FormatMoney(decimal value)
            => value.ToString("N2", CultureInfo.CurrentCulture) + " €";

        private static string FormatArea(double value)
            => value.ToString("0.##", CultureInfo.CurrentCulture) + " m²";

        private static bool HasDate(DateTime value)
            => value != default && value.Year > 1900;

        private static float DrawWrapped(PdfGraphics graphics, string? text, PdfFont font, PdfBrush brush,
            float x, float y, float width, float lineHeight)
        {
            foreach (var line in WrapText(font, text, width))
            {
                graphics.DrawString(line, font, brush, x, y);
                y += lineHeight;
            }
            return y;
        }

        private static List<string> WrapText(PdfFont font, string? text, float maxWidth)
        {
            var result = new List<string>();
            if (string.IsNullOrEmpty(text))
            {
                result.Add(string.Empty);
                return result;
            }

            string normalized = text.Replace("\r\n", "\n").Replace('\r', '\n');
            foreach (var paragraph in normalized.Split('\n'))
            {
                string trimmed = paragraph.Trim();
                if (trimmed.Length == 0)
                {
                    result.Add(string.Empty);
                    continue;
                }

                var words = trimmed.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                var line = new StringBuilder();
                foreach (var word in words)
                {
                    if (line.Length == 0)
                    {
                        if (font.MeasureString(word).Width <= maxWidth)
                        {
                            line.Append(word);
                        }
                        else
                        {
                            var chunk = new StringBuilder();
                            foreach (char ch in word)
                            {
                                string test = chunk.ToString() + ch;
                                if (chunk.Length > 0 && font.MeasureString(test).Width > maxWidth)
                                {
                                    result.Add(chunk.ToString());
                                    chunk.Clear();
                                }
                                chunk.Append(ch);
                            }
                            line.Append(chunk);
                        }
                    }
                    else
                    {
                        string candidate = line + " " + word;
                        if (font.MeasureString(candidate).Width <= maxWidth)
                        {
                            line.Clear().Append(candidate);
                        }
                        else
                        {
                            result.Add(line.ToString());
                            line.Clear().Append(word);
                        }
                    }
                }

                if (line.Length > 0)
                {
                    result.Add(line.ToString());
                }
            }

            if (result.Count == 0)
            {
                result.Add(string.Empty);
            }

            return result;
        }
    }
}
