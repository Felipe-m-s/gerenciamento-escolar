#nullable disable
using System.Drawing;
using System.Windows.Forms;

namespace GerenciamentoEscolar;

partial class FormRelatorios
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
        this.dgvPrevia = new DataGridView();
        this.colMatricula = new DataGridViewTextBoxColumn();
        this.colAluno = new DataGridViewTextBoxColumn();
        this.colDisciplina = new DataGridViewTextBoxColumn();
        this.lblPrevia = new Label();
        this.grpRelatorio = new GroupBox();
        this.lblRelatorio = new Label();
        this.cboRelatorio = new ComboBox();
        this.lblFiltro = new Label();
        this.cboDisciplina = new ComboBox();
        this.btnGerar = new Button();
        this.btnImprimir = new Button();
        this.btnExportar = new Button();
        this.lblTitulo = new Label();
        //
        // pnlConteudo
        //
        this.pnlConteudo.Name = "pnlConteudo";
        this.pnlConteudo.Dock = DockStyle.Fill;
        this.pnlConteudo.Padding = new Padding(16);
        this.pnlConteudo.BackColor = Color.FromArgb(240, 244, 248);
        this.pnlConteudo.Controls.Add(this.dgvPrevia);
        this.pnlConteudo.Controls.Add(this.lblPrevia);
        this.pnlConteudo.Controls.Add(this.grpRelatorio);
        this.pnlConteudo.Controls.Add(this.lblTitulo);
        //
        // dgvPrevia
        //
        this.dgvPrevia.Name = "dgvPrevia";
        this.dgvPrevia.Dock = DockStyle.Fill;
        this.dgvPrevia.ReadOnly = true;
        this.dgvPrevia.AllowUserToAddRows = false;
        this.dgvPrevia.AllowUserToDeleteRows = false;
        this.dgvPrevia.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        this.dgvPrevia.MultiSelect = false;
        this.dgvPrevia.RowHeadersVisible = false;
        this.dgvPrevia.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvPrevia.BackgroundColor = Color.White;
        this.dgvPrevia.BorderStyle = BorderStyle.FixedSingle;
        this.dgvPrevia.Columns.AddRange(new DataGridViewColumn[] { this.colMatricula, this.colAluno, this.colDisciplina });
        //
        // colMatricula
        //
        this.colMatricula.Name = "colMatricula";
        this.colMatricula.HeaderText = "Matrícula";
        //
        // colAluno
        //
        this.colAluno.Name = "colAluno";
        this.colAluno.HeaderText = "Aluno";
        //
        // colDisciplina
        //
        this.colDisciplina.Name = "colDisciplina";
        this.colDisciplina.HeaderText = "Disciplina";
        //
        // lblPrevia
        //
        this.lblPrevia.Name = "lblPrevia";
        this.lblPrevia.Text = "Pré-visualização";
        this.lblPrevia.Dock = DockStyle.Top;
        this.lblPrevia.Size = new Size(868, 28);
        this.lblPrevia.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        this.lblPrevia.ForeColor = Color.FromArgb(31, 78, 121);
        //
        // grpRelatorio
        //
        this.grpRelatorio.Name = "grpRelatorio";
        this.grpRelatorio.Text = "Selecione o relatório";
        this.grpRelatorio.Dock = DockStyle.Top;
        this.grpRelatorio.Size = new Size(868, 130);
        this.grpRelatorio.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        this.grpRelatorio.ForeColor = Color.FromArgb(31, 78, 121);
        this.grpRelatorio.Controls.Add(this.lblRelatorio);
        this.grpRelatorio.Controls.Add(this.cboRelatorio);
        this.grpRelatorio.Controls.Add(this.lblFiltro);
        this.grpRelatorio.Controls.Add(this.cboDisciplina);
        this.grpRelatorio.Controls.Add(this.btnGerar);
        this.grpRelatorio.Controls.Add(this.btnImprimir);
        this.grpRelatorio.Controls.Add(this.btnExportar);
        //
        // lblRelatorio
        //
        this.lblRelatorio.Name = "lblRelatorio";
        this.lblRelatorio.Text = "Relatório";
        this.lblRelatorio.Location = new Point(16, 33);
        this.lblRelatorio.AutoSize = true;
        this.lblRelatorio.Font = new Font("Segoe UI", 9F);
        this.lblRelatorio.ForeColor = Color.DimGray;
        //
        // cboRelatorio
        //
        this.cboRelatorio.Name = "cboRelatorio";
        this.cboRelatorio.Location = new Point(16, 52);
        this.cboRelatorio.Size = new Size(330, 29);
        this.cboRelatorio.DropDownStyle = ComboBoxStyle.DropDownList;
        this.cboRelatorio.Font = new Font("Segoe UI", 10F);
        this.cboRelatorio.ForeColor = Color.Black;
        this.cboRelatorio.Items.AddRange(new object[] { "Alunos por disciplina", "Professores por disciplina", "Disciplinas: código e carga horária" });
        this.cboRelatorio.SelectedIndex = 0;
        //
        // lblFiltro
        //
        this.lblFiltro.Name = "lblFiltro";
        this.lblFiltro.Text = "Filtro de disciplina";
        this.lblFiltro.Location = new Point(370, 33);
        this.lblFiltro.AutoSize = true;
        this.lblFiltro.Font = new Font("Segoe UI", 9F);
        this.lblFiltro.ForeColor = Color.DimGray;
        //
        // cboDisciplina
        //
        this.cboDisciplina.Name = "cboDisciplina";
        this.cboDisciplina.Location = new Point(370, 52);
        this.cboDisciplina.Size = new Size(250, 29);
        this.cboDisciplina.DropDownStyle = ComboBoxStyle.DropDownList;
        this.cboDisciplina.Font = new Font("Segoe UI", 10F);
        this.cboDisciplina.ForeColor = Color.Black;
        this.cboDisciplina.Items.AddRange(new object[] { "Todas as disciplinas" });
        this.cboDisciplina.SelectedIndex = 0;
        //
        // btnGerar
        //
        this.btnGerar.Name = "btnGerar";
        this.btnGerar.Text = "Gerar";
        this.btnGerar.Location = new Point(16, 88);
        this.btnGerar.Size = new Size(90, 32);
        this.btnGerar.BackColor = Color.FromArgb(220, 240, 224);
        this.btnGerar.FlatStyle = FlatStyle.Flat;
        this.btnGerar.ForeColor = Color.Black;
        this.btnGerar.Font = new Font("Segoe UI", 9F);
        this.btnGerar.UseVisualStyleBackColor = false;
        //
        // btnImprimir
        //
        this.btnImprimir.Name = "btnImprimir";
        this.btnImprimir.Text = "Imprimir";
        this.btnImprimir.Location = new Point(116, 88);
        this.btnImprimir.Size = new Size(90, 32);
        this.btnImprimir.BackColor = Color.FromArgb(221, 235, 247);
        this.btnImprimir.FlatStyle = FlatStyle.Flat;
        this.btnImprimir.ForeColor = Color.Black;
        this.btnImprimir.Font = new Font("Segoe UI", 9F);
        this.btnImprimir.UseVisualStyleBackColor = false;
        //
        // btnExportar
        //
        this.btnExportar.Name = "btnExportar";
        this.btnExportar.Text = "Exportar";
        this.btnExportar.Location = new Point(216, 88);
        this.btnExportar.Size = new Size(90, 32);
        this.btnExportar.BackColor = Color.FromArgb(221, 235, 247);
        this.btnExportar.FlatStyle = FlatStyle.Flat;
        this.btnExportar.ForeColor = Color.Black;
        this.btnExportar.Font = new Font("Segoe UI", 9F);
        this.btnExportar.UseVisualStyleBackColor = false;
        //
        // lblTitulo
        //
        this.lblTitulo.Name = "lblTitulo";
        this.lblTitulo.Text = "Relatórios";
        this.lblTitulo.Dock = DockStyle.Top;
        this.lblTitulo.Size = new Size(868, 40);
        this.lblTitulo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        this.lblTitulo.ForeColor = Color.FromArgb(31, 78, 121);
        //
        // FormRelatorios
        //
        this.ClientSize = new Size(900, 650);
        this.Controls.Add(this.pnlConteudo);
        this.Name = "FormRelatorios";
        this.Text = "Gerenciamento Escolar - Relatórios";
    }

    private Panel pnlConteudo;
    private DataGridView dgvPrevia;
    private DataGridViewTextBoxColumn colMatricula;
    private DataGridViewTextBoxColumn colAluno;
    private DataGridViewTextBoxColumn colDisciplina;
    private Label lblPrevia;
    private GroupBox grpRelatorio;
    private Label lblRelatorio;
    private ComboBox cboRelatorio;
    private Label lblFiltro;
    private ComboBox cboDisciplina;
    private Button btnGerar;
    private Button btnImprimir;
    private Button btnExportar;
    private Label lblTitulo;
}