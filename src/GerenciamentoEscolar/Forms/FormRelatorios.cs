using GerenciamentoEscolar.Models;
using GerenciamentoEscolar.Reports;
using GerenciamentoEscolar.Services;

namespace GerenciamentoEscolar;

public partial class FormRelatorios : FormBase
{
    RelatorioDados? relatorioAtual;

    public FormRelatorios()
    {
        InitializeComponent();
        cboRelatorio.SelectedIndexChanged += cboRelatorio_SelectedIndexChanged;
        cboDisciplina.SelectedIndexChanged += cboDisciplina_SelectedIndexChanged;
        btnGerar.Click += btnGerar_Click;
        btnImprimir.Click += btnImprimir_Click;
        btnExportar.Click += btnExportar_Click;
    }

    protected override void OnVisibleChanged(EventArgs e)
    {
        base.OnVisibleChanged(e);
        if (Visible)
        {
            CarregarFiltroDisciplinas();
            AtualizarEstadoFiltro();
            GerarRelatorio();
        }
    }

    void CarregarFiltroDisciplinas()
    {
        try
        {
            int? disciplinaAnteriorId = (cboDisciplina.SelectedItem as Disciplina)?.Id;

            cboDisciplina.Items.Clear();
            cboDisciplina.Items.Add("Todas as disciplinas");

            foreach (var disciplina in DisciplinaService.Listar())
                cboDisciplina.Items.Add(disciplina);

            int indiceSelecionar = 0;
            if (disciplinaAnteriorId.HasValue)
            {
                for (int i = 1; i < cboDisciplina.Items.Count; i++)
                {
                    if (cboDisciplina.Items[i] is Disciplina d && d.Id == disciplinaAnteriorId.Value)
                    {
                        indiceSelecionar = i;
                        break;
                    }
                }
            }

            cboDisciplina.SelectedIndex = indiceSelecionar;
        }
        catch (Exception ex)
        {
            MessageBox.Show("Erro ao carregar disciplinas para filtro: " + ex.Message);
        }
    }

    void AtualizarEstadoFiltro()
    {
        // O filtro por disciplina se aplica aos relatórios de alunos e professores por disciplina
        bool filtroAplicavel = cboRelatorio.SelectedIndex != 2;
        cboDisciplina.Enabled = filtroAplicavel;
        if (!filtroAplicavel && cboDisciplina.Items.Count > 0)
            cboDisciplina.SelectedIndex = 0;
    }

    void GerarRelatorio()
    {
        try
        {
            var disciplinaFiltro = cboDisciplina.Enabled
                ? cboDisciplina.SelectedItem as Disciplina
                : null;

            relatorioAtual = RelatorioService.Gerar(cboRelatorio.SelectedIndex, disciplinaFiltro);

            dgvPrevia.Rows.Clear();
            dgvPrevia.Columns.Clear();

            foreach (var coluna in relatorioAtual.Colunas)
                dgvPrevia.Columns.Add(coluna, coluna);

            foreach (var linha in relatorioAtual.Linhas)
                dgvPrevia.Rows.Add(linha);

            dgvPrevia.ClearSelection();
            lblPrevia.Text = $"Pré-visualização · {relatorioAtual.Titulo} ({relatorioAtual.Linhas.Count} registro(s))";
        }
        catch (Exception ex)
        {
            MessageBox.Show("Erro ao gerar relatório: " + ex.Message);
        }
    }

    void cboRelatorio_SelectedIndexChanged(object? sender, EventArgs e)
    {
        AtualizarEstadoFiltro();
        GerarRelatorio();
    }

    void cboDisciplina_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (cboDisciplina.Enabled)
            GerarRelatorio();
    }

    void btnGerar_Click(object? sender, EventArgs e) => GerarRelatorio();

    void btnImprimir_Click(object? sender, EventArgs e)
    {
        if (relatorioAtual == null)
            GerarRelatorio();

        if (relatorioAtual == null || relatorioAtual.Linhas.Count == 0)
        {
            MessageBox.Show("Não há dados no relatório atual para imprimir.");
            return;
        }

        try
        {
            RelatorioGerador.Imprimir(relatorioAtual, this);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Erro ao preparar impressão: " + ex.Message);
        }
    }

    void btnExportar_Click(object? sender, EventArgs e)
    {
        if (relatorioAtual == null)
            GerarRelatorio();

        if (relatorioAtual == null || relatorioAtual.Linhas.Count == 0)
        {
            MessageBox.Show("Não há dados no relatório atual para exportar.");
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Title = "Exportar relatório",
            Filter = "Arquivo CSV (*.csv)|*.csv|Arquivo de Texto (*.txt)|*.txt",
            FileName = $"relatorio_{DateTime.Now:yyyyMMdd_HHmm}"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            RelatorioGerador.ExportarArquivo(relatorioAtual, dialog.FileName);
            MessageBox.Show("Relatório exportado com sucesso.");
        }
        catch (Exception ex)
        {
            MessageBox.Show("Erro ao exportar relatório: " + ex.Message);
        }
    }
}