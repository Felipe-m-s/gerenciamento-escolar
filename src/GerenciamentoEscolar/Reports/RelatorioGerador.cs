using System.Drawing.Printing;
using System.Text;
using GerenciamentoEscolar.Models;

namespace GerenciamentoEscolar.Reports;

public static class RelatorioGerador
{
    public static void ExportarArquivo(RelatorioDados dados, string caminhoArquivo)
    {
        var extensao = Path.GetExtension(caminhoArquivo).ToLowerInvariant();
        var conteudo = extensao == ".csv"
            ? GerarCsv(dados)
            : GerarTexto(dados);

        File.WriteAllText(caminhoArquivo, conteudo, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
    }

    static string GerarCsv(RelatorioDados dados)
    {
        var sb = new StringBuilder();
        sb.AppendLine(string.Join(";", dados.Colunas.Select(EscaparCsv)));

        foreach (var linha in dados.Linhas)
            sb.AppendLine(string.Join(";", linha.Select(EscaparCsv)));

        return sb.ToString();
    }

    static string EscaparCsv(string valor)
    {
        if (valor.Contains(';') || valor.Contains('"') || valor.Contains('\n'))
            return $"\"{valor.Replace("\"", "\"\"")}\"";
        return valor;
    }

    static string GerarTexto(RelatorioDados dados)
    {
        var sb = new StringBuilder();
        sb.AppendLine("SISTEMA DE GERENCIAMENTO ESCOLAR");
        sb.AppendLine($"Relatório: {dados.Titulo}");
        sb.AppendLine($"Filtro de disciplina: {dados.FiltroDescricao}");
        sb.AppendLine($"Emitido em: {DateTime.Now:dd/MM/yyyy HH:mm}");
        sb.AppendLine(new string('-', 80));
        sb.AppendLine(string.Join(" | ", dados.Colunas));
        sb.AppendLine(new string('-', 80));

        foreach (var linha in dados.Linhas)
            sb.AppendLine(string.Join(" | ", linha));

        sb.AppendLine(new string('-', 80));
        sb.AppendLine($"Total de registros: {dados.Linhas.Count}");
        return sb.ToString();
    }

    public static void Imprimir(RelatorioDados dados, IWin32Window janelaPai)
    {
        int linhaAtual = 0;
        int pagina = 0;

        using var doc = new PrintDocument();
        doc.DocumentName = $"Relatório - {dados.Titulo}";

        doc.BeginPrint += (_, _) =>
        {
            linhaAtual = 0;
            pagina = 0;
        };

        doc.PrintPage += (_, e) =>
        {
            if (e.Graphics == null) return;
            pagina++;

            using var fonteSistema = new Font("Segoe UI", 9F, FontStyle.Bold);
            using var fonteTitulo = new Font("Segoe UI", 14F, FontStyle.Bold);
            using var fonteSubtitulo = new Font("Segoe UI", 9F);
            using var fonteCabecalho = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            using var fonteLinha = new Font("Segoe UI", 9.5F);
            using var pincelAzul = new SolidBrush(Color.FromArgb(31, 78, 121));
            using var pincelFundoCabecalho = new SolidBrush(Color.FromArgb(221, 235, 247));
            using var canetaGrade = new Pen(Color.LightGray);

            float x = e.MarginBounds.Left;
            float y = e.MarginBounds.Top;
            float larguraTotal = e.MarginBounds.Width;

            e.Graphics.DrawString("GERENCIAMENTO ESCOLAR", fonteSistema, pincelAzul, x, y);
            y += 18;
            e.Graphics.DrawString(dados.Titulo, fonteTitulo, Brushes.Black, x, y);
            y += 28;
            e.Graphics.DrawString(
                $"Filtro: {dados.FiltroDescricao}   |   Emitido em: {DateTime.Now:dd/MM/yyyy HH:mm}",
                fonteSubtitulo, Brushes.DimGray, x, y);
            y += 26;

            int qtdColunas = Math.Max(1, dados.Colunas.Count);
            float larguraColuna = larguraTotal / qtdColunas;
            float alturaLinha = 24f;

            // Cabeçalho da tabela
            e.Graphics.FillRectangle(pincelFundoCabecalho, x, y, larguraTotal, alturaLinha);
            e.Graphics.DrawRectangle(canetaGrade, x, y, larguraTotal, alturaLinha);
            for (int c = 0; c < dados.Colunas.Count; c++)
            {
                var retangulo = new RectangleF(x + c * larguraColuna + 4, y + 4, larguraColuna - 8, alturaLinha - 6);
                e.Graphics.DrawString(dados.Colunas[c], fonteCabecalho, pincelAzul, retangulo);
            }
            y += alturaLinha;

            // Linhas de dados
            while (linhaAtual < dados.Linhas.Count)
            {
                if (y + alturaLinha > e.MarginBounds.Bottom - 25)
                {
                    e.HasMorePages = true;
                    return;
                }

                var linha = dados.Linhas[linhaAtual];
                e.Graphics.DrawRectangle(canetaGrade, x, y, larguraTotal, alturaLinha);
                for (int c = 0; c < linha.Length && c < qtdColunas; c++)
                {
                    var retangulo = new RectangleF(x + c * larguraColuna + 4, y + 4, larguraColuna - 8, alturaLinha - 6);
                    e.Graphics.DrawString(linha[c], fonteLinha, Brushes.Black, retangulo);
                }

                y += alturaLinha;
                linhaAtual++;
            }

            // Rodapé final
            y += 8;
            e.Graphics.DrawString(
                $"Total de registros: {dados.Linhas.Count}   |   Página {pagina}",
                fonteSubtitulo, Brushes.DimGray, x, y);
            e.HasMorePages = false;
        };

        using var preview = new PrintPreviewDialog
        {
            Document = doc,
            Width = 950,
            Height = 700,
            StartPosition = FormStartPosition.CenterParent
        };
        preview.ShowDialog(janelaPai);
    }
}