using GerenciamentoEscolar.Models;
using GerenciamentoEscolar.Services;

namespace GerenciamentoEscolar;

public partial class FormMatriculas : FormBase
{
    public FormMatriculas()
    {
        InitializeComponent();
        cboDisciplina.SelectedIndexChanged += cboDisciplina_SelectedIndexChanged;
        btnIncluirAlunos.Click += btnIncluirAlunos_Click;
        btnRemoverAlunos.Click += btnRemoverAlunos_Click;
        btnIncluirProfessores.Click += btnIncluirProfessores_Click;
        btnRemoverProfessores.Click += btnRemoverProfessores_Click;
    }

    protected override void OnVisibleChanged(EventArgs e)
    {
        base.OnVisibleChanged(e);
        if (Visible)
        {
            CarregarCombos();
        }
    }

    void CarregarCombos()
    {
        try
        {
            int? disciplinaAnteriorId = (cboDisciplina.SelectedItem as Disciplina)?.Id;

            var disciplinas = DisciplinaService.Listar();
            cboDisciplina.DataSource = null;
            cboDisciplina.DataSource = disciplinas;

            if (disciplinaAnteriorId.HasValue)
            {
                var indice = disciplinas.FindIndex(d => d.Id == disciplinaAnteriorId.Value);
                if (indice >= 0)
                    cboDisciplina.SelectedIndex = indice;
            }

            cboAlunos.DataSource = null;
            cboAlunos.DataSource = AlunoService.Listar();

            cboProfessores.DataSource = null;
            cboProfessores.DataSource = ProfessorService.Listar();

            CarregarListasDaDisciplina();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Erro ao carregar dados: " + ex.Message);
        }
    }

    void CarregarListasDaDisciplina()
    {
        if (cboDisciplina.SelectedItem is not Disciplina disciplina)
        {
            lstAlunos.DataSource = null;
            lstProfessores.DataSource = null;
            return;
        }

        try
        {
            lstAlunos.DataSource = null;
            lstAlunos.DataSource = MatriculaService.ListarAlunosPorDisciplina(disciplina.Id);
            lstAlunos.ClearSelected();

            lstProfessores.DataSource = null;
            lstProfessores.DataSource = MatriculaService.ListarProfessoresPorDisciplina(disciplina.Id);
            lstProfessores.ClearSelected();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Erro ao carregar matrículas e vínculos: " + ex.Message);
        }
    }

    void cboDisciplina_SelectedIndexChanged(object? sender, EventArgs e) =>
        CarregarListasDaDisciplina();

    void btnIncluirAlunos_Click(object? sender, EventArgs e)
    {
        int idDisciplina = (cboDisciplina.SelectedItem as Disciplina)?.Id ?? 0;
        int idAluno = (cboAlunos.SelectedItem as Aluno)?.Id ?? 0;

        var resultado = MatriculaService.MatricularAluno(idAluno, idDisciplina);
        MessageBox.Show(resultado.Mensagem);

        if (resultado.Sucesso)
            CarregarListasDaDisciplina();
    }

    void btnRemoverAlunos_Click(object? sender, EventArgs e)
    {
        if (cboDisciplina.SelectedItem is not Disciplina disciplina)
        {
            MessageBox.Show("Selecione uma disciplina.");
            return;
        }

        if (lstAlunos.SelectedItem is not Aluno aluno)
        {
            MessageBox.Show("Selecione um aluno matriculado na lista para remover.");
            return;
        }

        var confirmacao = MessageBox.Show(
            $"Deseja remover o aluno \"{aluno.Nome}\" da disciplina \"{disciplina.Nome}\"?",
            "Confirmar remoção",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirmacao != DialogResult.Yes) return;

        var resultado = MatriculaService.RemoverMatricula(aluno.Id, disciplina.Id);
        MessageBox.Show(resultado.Mensagem);

        if (resultado.Sucesso)
            CarregarListasDaDisciplina();
    }

    void btnIncluirProfessores_Click(object? sender, EventArgs e)
    {
        int idDisciplina = (cboDisciplina.SelectedItem as Disciplina)?.Id ?? 0;
        int idProfessor = (cboProfessores.SelectedItem as Professor)?.Id ?? 0;

        var resultado = MatriculaService.VincularProfessor(idProfessor, idDisciplina);
        MessageBox.Show(resultado.Mensagem);

        if (resultado.Sucesso)
            CarregarListasDaDisciplina();
    }

    void btnRemoverProfessores_Click(object? sender, EventArgs e)
    {
        if (cboDisciplina.SelectedItem is not Disciplina disciplina)
        {
            MessageBox.Show("Selecione uma disciplina.");
            return;
        }

        if (lstProfessores.SelectedItem is not Professor professor)
        {
            MessageBox.Show("Selecione um professor vinculado na lista para remover.");
            return;
        }

        var confirmacao = MessageBox.Show(
            $"Deseja remover o professor \"{professor.Nome}\" da disciplina \"{disciplina.Nome}\"?",
            "Confirmar remoção",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirmacao != DialogResult.Yes) return;

        var resultado = MatriculaService.RemoverVinculo(professor.Id, disciplina.Id);
        MessageBox.Show(resultado.Mensagem);

        if (resultado.Sucesso)
            CarregarListasDaDisciplina();
    }
}