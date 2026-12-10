using GerenciamentoEscolar.Models;
using GerenciamentoEscolar.Services;

namespace GerenciamentoEscolar;

public partial class FormProfessores : FormBase
{
    int professorSelecionadoId;

    public FormProfessores()
    {
        InitializeComponent();
        btnNovo.Click += btnNovo_Click;
        btnExcluir.Click += btnExcluir_Click;
        btnSalvar.Click += btnSalvar_Click;
        dgvProfessores.CellClick += dgvProfessores_CellClick;
    }

    protected override void OnVisibleChanged(EventArgs e)
    {
        base.OnVisibleChanged(e);
        if (Visible)
        {
            CarregarTabela();
            LimparCampos();
        }
    }

    void CarregarTabela()
    {
        try
        {
            dgvProfessores.Rows.Clear();
            foreach (var professor in ProfessorService.Listar())
            {
                int idx = dgvProfessores.Rows.Add(
                    professor.IdentificacaoFuncional,
                    professor.Nome,
                    professor.Email,
                    professor.AreaAtuacao);
                dgvProfessores.Rows[idx].Tag = professor;
            }
            dgvProfessores.ClearSelection();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Erro ao carregar professores: " + ex.Message);
        }
    }

    void LimparCampos()
    {
        professorSelecionadoId = 0;
        txtNome.Clear();
        txtIdentificacao.Clear();
        txtEmail.Clear();
        txtArea.Clear();
        dgvProfessores.ClearSelection();
        txtNome.Focus();
    }

    void dgvProfessores_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        if (dgvProfessores.Rows[e.RowIndex].Tag is Professor professor)
        {
            professorSelecionadoId = professor.Id;
            txtNome.Text = professor.Nome;
            txtIdentificacao.Text = professor.IdentificacaoFuncional;
            txtEmail.Text = professor.Email;
            txtArea.Text = professor.AreaAtuacao;
        }
    }

    void btnNovo_Click(object? sender, EventArgs e) => LimparCampos();

    void btnSalvar_Click(object? sender, EventArgs e)
    {
        var professor = new Professor
        {
            Id = professorSelecionadoId,
            IdentificacaoFuncional = txtIdentificacao.Text,
            Nome = txtNome.Text,
            Email = txtEmail.Text,
            AreaAtuacao = txtArea.Text
        };

        var resultado = ProfessorService.Salvar(professor);
        MessageBox.Show(resultado.Mensagem);

        if (resultado.Sucesso)
        {
            CarregarTabela();
            LimparCampos();
        }
    }

    void btnExcluir_Click(object? sender, EventArgs e)
    {
        if (professorSelecionadoId <= 0)
        {
            MessageBox.Show("Selecione um professor na tabela para excluir.");
            return;
        }

        var confirmacao = MessageBox.Show(
            $"Deseja realmente excluir o professor \"{txtNome.Text}\"?",
            "Confirmar exclusão",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirmacao != DialogResult.Yes) return;

        var resultado = ProfessorService.Excluir(professorSelecionadoId);
        MessageBox.Show(resultado.Mensagem);

        if (resultado.Sucesso)
        {
            CarregarTabela();
            LimparCampos();
        }
    }
}