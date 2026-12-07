#nullable disable
using System.Drawing;
using System.Windows.Forms;

namespace GerenciamentoEscolar;

partial class FormInicio
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.pnlConteudo = new Panel();
        this.grpAcesso = new GroupBox();
        this.btnNovoAluno = new Button();
        this.btnNovoProfessor = new Button();
        this.btnNovaDisciplina = new Button();
        this.btnMatriculas = new Button();
        this.btnRelatorio = new Button();
        this.pnlCards = new Panel();
        this.cardDisciplinas = new Panel();
        this.lblDisciplinasTitulo = new Label();
        this.lblTotalDisciplinas = new Label();
        this.cardProfessores = new Panel();
        this.lblProfessoresTitulo = new Label();
        this.lblTotalProfessores = new Label();
        this.cardAlunos = new Panel();
        this.lblAlunosTitulo = new Label();
        this.lblTotalAlunos = new Label();
        this.lblVisao = new Label();
        this.lblTitulo = new Label();
        //
        // pnlConteudo
        //
        this.pnlConteudo.Name = "pnlConteudo";
        this.pnlConteudo.Dock = DockStyle.Fill;
        this.pnlConteudo.Padding = new Padding(16);
        this.pnlConteudo.BackColor = Color.FromArgb(240, 244, 248);
        this.pnlConteudo.Controls.Add(this.grpAcesso);
        this.pnlConteudo.Controls.Add(this.pnlCards);
        this.pnlConteudo.Controls.Add(this.lblVisao);
        this.pnlConteudo.Controls.Add(this.lblTitulo);
        //
        // grpAcesso
        //
        this.grpAcesso.Name = "grpAcesso";
        this.grpAcesso.Text = "Acesso rápido";
        this.grpAcesso.Dock = DockStyle.Top;
        this.grpAcesso.Size = new Size(868, 130);
        this.grpAcesso.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        this.grpAcesso.ForeColor = Color.FromArgb(31, 78, 121);
        this.grpAcesso.Controls.Add(this.btnNovoAluno);
        this.grpAcesso.Controls.Add(this.btnNovoProfessor);
        this.grpAcesso.Controls.Add(this.btnNovaDisciplina);
        this.grpAcesso.Controls.Add(this.btnMatriculas);
        this.grpAcesso.Controls.Add(this.btnRelatorio);
        //
        // btnNovoAluno
        //
        this.btnNovoAluno.Name = "btnNovoAluno";
        this.btnNovoAluno.Text = "Novo aluno";
        this.btnNovoAluno.Location = new Point(16, 35);
        this.btnNovoAluno.Size = new Size(140, 32);
        this.btnNovoAluno.BackColor = Color.FromArgb(221, 235, 247);
        this.btnNovoAluno.FlatStyle = FlatStyle.Flat;
        this.btnNovoAluno.ForeColor = Color.Black;
        this.btnNovoAluno.Font = new Font("Segoe UI", 9F);
        this.btnNovoAluno.UseVisualStyleBackColor = false;
        this.btnNovoAluno.Click += new System.EventHandler(this.btnNovoAluno_Click);
        //
        // btnNovoProfessor
        //
        this.btnNovoProfessor.Name = "btnNovoProfessor";
        this.btnNovoProfessor.Text = "Novo professor";
        this.btnNovoProfessor.Location = new Point(166, 35);
        this.btnNovoProfessor.Size = new Size(140, 32);
        this.btnNovoProfessor.BackColor = Color.FromArgb(221, 235, 247);
        this.btnNovoProfessor.FlatStyle = FlatStyle.Flat;
        this.btnNovoProfessor.ForeColor = Color.Black;
        this.btnNovoProfessor.Font = new Font("Segoe UI", 9F);
        this.btnNovoProfessor.UseVisualStyleBackColor = false;
        this.btnNovoProfessor.Click += new System.EventHandler(this.btnNovoProfessor_Click);
        //
        // btnNovaDisciplina
        //
        this.btnNovaDisciplina.Name = "btnNovaDisciplina";
        this.btnNovaDisciplina.Text = "Nova disciplina";
        this.btnNovaDisciplina.Location = new Point(316, 35);
        this.btnNovaDisciplina.Size = new Size(140, 32);
        this.btnNovaDisciplina.BackColor = Color.FromArgb(221, 235, 247);
        this.btnNovaDisciplina.FlatStyle = FlatStyle.Flat;
        this.btnNovaDisciplina.ForeColor = Color.Black;
        this.btnNovaDisciplina.Font = new Font("Segoe UI", 9F);
        this.btnNovaDisciplina.UseVisualStyleBackColor = false;
        this.btnNovaDisciplina.Click += new System.EventHandler(this.btnNovaDisciplina_Click);
        //
        // btnMatriculas
        //
        this.btnMatriculas.Name = "btnMatriculas";
        this.btnMatriculas.Text = "Gerenciar matrículas";
        this.btnMatriculas.Location = new Point(16, 80);
        this.btnMatriculas.Size = new Size(190, 32);
        this.btnMatriculas.BackColor = Color.FromArgb(221, 235, 247);
        this.btnMatriculas.FlatStyle = FlatStyle.Flat;
        this.btnMatriculas.ForeColor = Color.Black;
        this.btnMatriculas.Font = new Font("Segoe UI", 9F);
        this.btnMatriculas.UseVisualStyleBackColor = false;
        this.btnMatriculas.Click += new System.EventHandler(this.btnMatriculas_Click);
        //
        // btnRelatorio
        //
        this.btnRelatorio.Name = "btnRelatorio";
        this.btnRelatorio.Text = "Emitir relatório";
        this.btnRelatorio.Location = new Point(216, 80);
        this.btnRelatorio.Size = new Size(190, 32);
        this.btnRelatorio.BackColor = Color.FromArgb(221, 235, 247);
        this.btnRelatorio.FlatStyle = FlatStyle.Flat;
        this.btnRelatorio.ForeColor = Color.Black;
        this.btnRelatorio.Font = new Font("Segoe UI", 9F);
        this.btnRelatorio.UseVisualStyleBackColor = false;
        this.btnRelatorio.Click += new System.EventHandler(this.btnRelatorio_Click);
        //
        // pnlCards
        //
        this.pnlCards.Name = "pnlCards";
        this.pnlCards.Dock = DockStyle.Top;
        this.pnlCards.Size = new Size(868, 110);
        this.pnlCards.Controls.Add(this.cardDisciplinas);
        this.pnlCards.Controls.Add(this.cardProfessores);
        this.pnlCards.Controls.Add(this.cardAlunos);
        //
        // cardDisciplinas
        //
        this.cardDisciplinas.Name = "cardDisciplinas";
        this.cardDisciplinas.Location = new Point(340, 0);
        this.cardDisciplinas.Size = new Size(160, 95);
        this.cardDisciplinas.BackColor = Color.FromArgb(221, 235, 247);
        this.cardDisciplinas.Controls.Add(this.lblDisciplinasTitulo);
        this.cardDisciplinas.Controls.Add(this.lblTotalDisciplinas);
        //
        // lblDisciplinasTitulo
        //
        this.lblDisciplinasTitulo.Name = "lblDisciplinasTitulo";
        this.lblDisciplinasTitulo.Text = "DISCIPLINAS";
        this.lblDisciplinasTitulo.Location = new Point(10, 8);
        this.lblDisciplinasTitulo.AutoSize = true;
        this.lblDisciplinasTitulo.Font = new Font("Segoe UI", 8.5F);
        this.lblDisciplinasTitulo.ForeColor = Color.DimGray;
        //
        // lblTotalDisciplinas
        //
        this.lblTotalDisciplinas.Name = "lblTotalDisciplinas";
        this.lblTotalDisciplinas.Text = "0";
        this.lblTotalDisciplinas.Location = new Point(8, 35);
        this.lblTotalDisciplinas.AutoSize = true;
        this.lblTotalDisciplinas.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        this.lblTotalDisciplinas.ForeColor = Color.FromArgb(31, 78, 121);
        //
        // cardProfessores
        //
        this.cardProfessores.Name = "cardProfessores";
        this.cardProfessores.Location = new Point(170, 0);
        this.cardProfessores.Size = new Size(160, 95);
        this.cardProfessores.BackColor = Color.FromArgb(221, 235, 247);
        this.cardProfessores.Controls.Add(this.lblProfessoresTitulo);
        this.cardProfessores.Controls.Add(this.lblTotalProfessores);
        //
        // lblProfessoresTitulo
        //
        this.lblProfessoresTitulo.Name = "lblProfessoresTitulo";
        this.lblProfessoresTitulo.Text = "PROFESSORES";
        this.lblProfessoresTitulo.Location = new Point(10, 8);
        this.lblProfessoresTitulo.AutoSize = true;
        this.lblProfessoresTitulo.Font = new Font("Segoe UI", 8.5F);
        this.lblProfessoresTitulo.ForeColor = Color.DimGray;
        //
        // lblTotalProfessores
        //
        this.lblTotalProfessores.Name = "lblTotalProfessores";
        this.lblTotalProfessores.Text = "0";
        this.lblTotalProfessores.Location = new Point(8, 35);
        this.lblTotalProfessores.AutoSize = true;
        this.lblTotalProfessores.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        this.lblTotalProfessores.ForeColor = Color.FromArgb(31, 78, 121);
        //
        // cardAlunos
        //
        this.cardAlunos.Name = "cardAlunos";
        this.cardAlunos.Location = new Point(0, 0);
        this.cardAlunos.Size = new Size(160, 95);
        this.cardAlunos.BackColor = Color.FromArgb(221, 235, 247);
        this.cardAlunos.Controls.Add(this.lblAlunosTitulo);
        this.cardAlunos.Controls.Add(this.lblTotalAlunos);
        //
        // lblAlunosTitulo
        //
        this.lblAlunosTitulo.Name = "lblAlunosTitulo";
        this.lblAlunosTitulo.Text = "ALUNOS";
        this.lblAlunosTitulo.Location = new Point(10, 8);
        this.lblAlunosTitulo.AutoSize = true;
        this.lblAlunosTitulo.Font = new Font("Segoe UI", 8.5F);
        this.lblAlunosTitulo.ForeColor = Color.DimGray;
        //
        // lblTotalAlunos
        //
        this.lblTotalAlunos.Name = "lblTotalAlunos";
        this.lblTotalAlunos.Text = "0";
        this.lblTotalAlunos.Location = new Point(8, 35);
        this.lblTotalAlunos.AutoSize = true;
        this.lblTotalAlunos.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        this.lblTotalAlunos.ForeColor = Color.FromArgb(31, 78, 121);
        //
        // lblVisao
        //
        this.lblVisao.Name = "lblVisao";
        this.lblVisao.Text = "Visão geral";
        this.lblVisao.Dock = DockStyle.Top;
        this.lblVisao.Size = new Size(868, 30);
        this.lblVisao.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        this.lblVisao.ForeColor = Color.FromArgb(31, 78, 121);
        //
        // lblTitulo
        //
        this.lblTitulo.Name = "lblTitulo";
        this.lblTitulo.Text = "Gerenciamento Escolar";
        this.lblTitulo.Dock = DockStyle.Top;
        this.lblTitulo.Size = new Size(868, 40);
        this.lblTitulo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        this.lblTitulo.ForeColor = Color.FromArgb(31, 78, 121);
        //
        // FormInicio
        //
        this.ClientSize = new Size(900, 650);
        this.Controls.Add(this.pnlConteudo);
        this.Name = "FormInicio";
        this.Text = "Gerenciamento Escolar - Início";
    }

    private Panel pnlConteudo;
    private GroupBox grpAcesso;
    private Button btnNovoAluno;
    private Button btnNovoProfessor;
    private Button btnNovaDisciplina;
    private Button btnMatriculas;
    private Button btnRelatorio;
    private Panel pnlCards;
    private Panel cardDisciplinas;
    private Label lblDisciplinasTitulo;
    private Label lblTotalDisciplinas;
    private Panel cardProfessores;
    private Label lblProfessoresTitulo;
    private Label lblTotalProfessores;
    private Panel cardAlunos;
    private Label lblAlunosTitulo;
    private Label lblTotalAlunos;
    private Label lblVisao;
    private Label lblTitulo;
}