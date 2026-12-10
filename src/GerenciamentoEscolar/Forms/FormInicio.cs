using GerenciamentoEscolar.Services;

namespace GerenciamentoEscolar;

public partial class FormInicio : FormBase
{
    public FormInicio()
    {
        InitializeComponent();
    }

    protected override void OnVisibleChanged(EventArgs e)
    {
        base.OnVisibleChanged(e);
        if (Visible)
            AtualizarContadores();
    }

    void AtualizarContadores()
    {
        try
        {
            var (alunos, professores, disciplinas) = RelatorioService.ObterTotais();
            lblTotalAlunos.Text = alunos.ToString();
            lblTotalProfessores.Text = professores.ToString();
            lblTotalDisciplinas.Text = disciplinas.ToString();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Erro ao carregar visão geral: " + ex.Message);
        }
    }

    void btnNovoAluno_Click(object? sender, EventArgs e) => Ir(typeof(FormAlunos));

    void btnNovoProfessor_Click(object? sender, EventArgs e) => Ir(typeof(FormProfessores));

    void btnNovaDisciplina_Click(object? sender, EventArgs e) => Ir(typeof(FormDisciplinas));

    void btnMatriculas_Click(object? sender, EventArgs e) => Ir(typeof(FormMatriculas));

    void btnRelatorio_Click(object? sender, EventArgs e) => Ir(typeof(FormRelatorios));
}