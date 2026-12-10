using GerenciamentoEscolar.Models;
using GerenciamentoEscolar.Services;

namespace GerenciamentoEscolar;

public partial class FormDisciplinas : FormBase
{
    int disciplinaSelecionadaId;

    public FormDisciplinas()
    {
        InitializeComponent();
        btnNovo.Click += btnNovo_Click;
        btnSalvar.Click += btnSalvar_Click;
        btnExcluir.Click += btnExcluir_Click;
        dgvDisciplinas.CellClick += dgvDisciplinas_CellClick;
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
            dgvDisciplinas.Rows.Clear();
            foreach (var disciplina in DisciplinaService.Listar())
            {
                int idx = dgvDisciplinas.Rows.Add(
                    disciplina.Codigo,
                    disciplina.Nome,
                    $"{disciplina.CargaHoraria} h");
                dgvDisciplinas.Rows[idx].Tag = disciplina;
            }
            dgvDisciplinas.ClearSelection();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Erro ao carregar disciplinas: " + ex.Message);
        }
    }

    void LimparCampos()
    {
        disciplinaSelecionadaId = 0;
        txtCodigo.Clear();
        txtNome.Clear();
        nudCargaHoraria.Value = 0;
        dgvDisciplinas.ClearSelection();
        txtCodigo.Focus();
    }

    void dgvDisciplinas_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        if (dgvDisciplinas.Rows[e.RowIndex].Tag is Disciplina disciplina)
        {
            disciplinaSelecionadaId = disciplina.Id;
            txtCodigo.Text = disciplina.Codigo;
            txtNome.Text = disciplina.Nome;
            nudCargaHoraria.Value = disciplina.CargaHoraria;
        }
    }

    void btnNovo_Click(object? sender, EventArgs e) => LimparCampos();

    void btnSalvar_Click(object? sender, EventArgs e)
    {
        var disciplina = new Disciplina
        {
            Id = disciplinaSelecionadaId,
            Codigo = txtCodigo.Text,
            Nome = txtNome.Text,
            CargaHoraria = (int)nudCargaHoraria.Value
        };

        var resultado = DisciplinaService.Salvar(disciplina);
        MessageBox.Show(resultado.Mensagem);

        if (resultado.Sucesso)
        {
            CarregarTabela();
            LimparCampos();
        }
    }

    void btnExcluir_Click(object? sender, EventArgs e)
    {
        if (disciplinaSelecionadaId <= 0)
        {
            MessageBox.Show("Selecione uma disciplina na tabela para excluir.");
            return;
        }

        var confirmacao = MessageBox.Show(
            $"Deseja realmente excluir a disciplina \"{txtNome.Text}\"?",
            "Confirmar exclusão",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirmacao != DialogResult.Yes) return;

        var resultado = DisciplinaService.Excluir(disciplinaSelecionadaId);
        MessageBox.Show(resultado.Mensagem);

        if (resultado.Sucesso)
        {
            CarregarTabela();
            LimparCampos();
        }
    }
}