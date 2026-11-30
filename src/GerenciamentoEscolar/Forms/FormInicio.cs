using System;
using System.Windows.Forms;
using GerenciamentoEscolar.Services;

namespace GerenciamentoEscolar.Forms
{
    public partial class FrmInicio : BaseForm
    {
        public FrmInicio()
        {
            InitializeComponent();
            lblTituloTela.Text = "Tela inicial";
            DestacarMenuAtivo(btnMenuInicio);

            btnRapidoAluno.Click += (s, e) => btnMenuAlunos.PerformClick();
            btnRapidoProfessor.Click += (s, e) => btnMenuProfessores.PerformClick();
            btnRapidoDisciplina.Click += (s, e) => btnMenuDisciplinas.PerformClick();
            btnRapidoMatriculas.Click += (s, e) => btnMenuMatriculas.PerformClick();
            btnRapidoRelatorios.Click += (s, e) => btnMenuRelatorios.PerformClick();

            CarregarTotais();
        }

        private void CarregarTotais()
        {
            try
            {
                var alunoService = new AlunoService();
                var professorService = new ProfessorService();
                var disciplinaService = new DisciplinaService();

                lblTotalAlunos.Text = alunoService.Listar().Count.ToString();
                lblTotalProfessores.Text = professorService.Listar().Count.ToString();
                lblTotalDisciplinas.Text = disciplinaService.Listar().Count.ToString();
                stlEstado.Text = "Dados carregados com sucesso";
            }
            catch (Exception ex)
            {
                stlEstado.Text = "Erro ao carregar totais";
                MessageBox.Show("Erro ao carregar indicadores: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}