using GerenciamentoEscolar.Models;
using GerenciamentoEscolar.Services;

namespace GerenciamentoEscolar;

public partial class FormAlunos : FormBase
{
    int alunoSelecionadoId;

    public FormAlunos()
    {
        InitializeComponent();
        btnNovo.Click += btnNovo_Click;
        btnExcluir.Click += btnExcluir_Click;
        btnSalvar.Click += btnSalvar_Click;
        dgvAlunos.CellClick += dgvAlunos_CellClick;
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
            dgvAlunos.Rows.Clear();
            foreach (var aluno in AlunoService.Listar())
            {
                int idx = dgvAlunos.Rows.Add(
                    aluno.Matricula,
                    aluno.Nome,
                    aluno.DataNascimento.ToString("dd/MM/yyyy"),
                    aluno.Email);
                dgvAlunos.Rows[idx].Tag = aluno;
            }
            dgvAlunos.ClearSelection();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Erro ao carregar alunos: " + ex.Message);
        }
    }

    void LimparCampos()
    {
        alunoSelecionadoId = 0;
        txtNome.Clear();
        txtMatricula.Clear();
        dtpNascimento.Value = DateTime.Today;
        txtEmail.Clear();
        dgvAlunos.ClearSelection();
        txtNome.Focus();
    }

    void dgvAlunos_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        if (dgvAlunos.Rows[e.RowIndex].Tag is Aluno aluno)
        {
            alunoSelecionadoId = aluno.Id;
            txtNome.Text = aluno.Nome;
            txtMatricula.Text = aluno.Matricula;
            dtpNascimento.Value = aluno.DataNascimento;
            txtEmail.Text = aluno.Email;
        }
    }

    void btnNovo_Click(object? sender, EventArgs e) => LimparCampos();

    void btnSalvar_Click(object? sender, EventArgs e)
    {
        var aluno = new Aluno
        {
            Id = alunoSelecionadoId,
            Matricula = txtMatricula.Text,
            Nome = txtNome.Text,
            DataNascimento = dtpNascimento.Value.Date,
            Email = txtEmail.Text
        };

        var resultado = AlunoService.Salvar(aluno);
        MessageBox.Show(resultado.Mensagem);

        if (resultado.Sucesso)
        {
            CarregarTabela();
            LimparCampos();
        }
    }

    void btnExcluir_Click(object? sender, EventArgs e)
    {
        if (alunoSelecionadoId <= 0)
        {
            MessageBox.Show("Selecione um aluno na tabela para excluir.");
            return;
        }

        var confirmacao = MessageBox.Show(
            $"Deseja realmente excluir o aluno \"{txtNome.Text}\"?",
            "Confirmar exclusão",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirmacao != DialogResult.Yes) return;

        var resultado = AlunoService.Excluir(alunoSelecionadoId);
        MessageBox.Show(resultado.Mensagem);

        if (resultado.Sucesso)
        {
            CarregarTabela();
            LimparCampos();
        }
    }
}