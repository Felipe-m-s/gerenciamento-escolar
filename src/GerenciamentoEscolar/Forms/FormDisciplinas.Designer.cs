#nullable disable
using System.Drawing;
using System.Windows.Forms;

namespace GerenciamentoEscolar;

partial class FormDisciplinas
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
        this.dgvDisciplinas = new DataGridView();
        this.colCodigo = new DataGridViewTextBoxColumn();
        this.colDisciplina = new DataGridViewTextBoxColumn();
        this.colCargaHoraria = new DataGridViewTextBoxColumn();
        this.lblRegistros = new Label();
        this.grpDados = new GroupBox();
        this.lblCodigo = new Label();
        this.txtCodigo = new TextBox();
        this.lblNome = new Label();
        this.txtNome = new TextBox();
        this.lblCargaHoraria = new Label();
        this.nudCargaHoraria = new NumericUpDown();
        this.btnNovo = new Button();
        this.btnSalvar = new Button();
        this.btnExcluir = new Button();
        this.lblTitulo = new Label();
        //
        // pnlConteudo
        //
        this.pnlConteudo.Name = "pnlConteudo";
        this.pnlConteudo.Dock = DockStyle.Fill;
        this.pnlConteudo.Padding = new Padding(16);
        this.pnlConteudo.BackColor = Color.FromArgb(240, 244, 248);
        this.pnlConteudo.Controls.Add(this.dgvDisciplinas);
        this.pnlConteudo.Controls.Add(this.lblRegistros);
        this.pnlConteudo.Controls.Add(this.grpDados);
        this.pnlConteudo.Controls.Add(this.lblTitulo);
        //
        // dgvDisciplinas
        //
        this.dgvDisciplinas.Name = "dgvDisciplinas";
        this.dgvDisciplinas.Dock = DockStyle.Fill;
        this.dgvDisciplinas.ReadOnly = true;
        this.dgvDisciplinas.AllowUserToAddRows = false;
        this.dgvDisciplinas.AllowUserToDeleteRows = false;
        this.dgvDisciplinas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        this.dgvDisciplinas.MultiSelect = false;
        this.dgvDisciplinas.RowHeadersVisible = false;
        this.dgvDisciplinas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvDisciplinas.BackgroundColor = Color.White;
        this.dgvDisciplinas.BorderStyle = BorderStyle.FixedSingle;
        this.dgvDisciplinas.Columns.AddRange(new DataGridViewColumn[] { this.colCodigo, this.colDisciplina, this.colCargaHoraria });
        //
        // colCodigo
        //
        this.colCodigo.Name = "colCodigo";
        this.colCodigo.HeaderText = "Código";
        //
        // colDisciplina
        //
        this.colDisciplina.Name = "colDisciplina";
        this.colDisciplina.HeaderText = "Disciplina";
        //
        // colCargaHoraria
        //
        this.colCargaHoraria.Name = "colCargaHoraria";
        this.colCargaHoraria.HeaderText = "Carga horária";
        //
        // lblRegistros
        //
        this.lblRegistros.Name = "lblRegistros";
        this.lblRegistros.Text = "Registros cadastrados";
        this.lblRegistros.Dock = DockStyle.Top;
        this.lblRegistros.Size = new Size(868, 28);
        this.lblRegistros.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        this.lblRegistros.ForeColor = Color.FromArgb(31, 78, 121);
        //
        // grpDados
        //
        this.grpDados.Name = "grpDados";
        this.grpDados.Text = "Dados do registro";
        this.grpDados.Dock = DockStyle.Top;
        this.grpDados.Size = new Size(868, 170);
        this.grpDados.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        this.grpDados.ForeColor = Color.FromArgb(31, 78, 121);
        this.grpDados.Controls.Add(this.lblCodigo);
        this.grpDados.Controls.Add(this.txtCodigo);
        this.grpDados.Controls.Add(this.lblNome);
        this.grpDados.Controls.Add(this.txtNome);
        this.grpDados.Controls.Add(this.lblCargaHoraria);
        this.grpDados.Controls.Add(this.nudCargaHoraria);
        this.grpDados.Controls.Add(this.btnNovo);
        this.grpDados.Controls.Add(this.btnSalvar);
        this.grpDados.Controls.Add(this.btnExcluir);
        //
        // lblCodigo
        //
        this.lblCodigo.Name = "lblCodigo";
        this.lblCodigo.Text = "Código";
        this.lblCodigo.Location = new Point(16, 33);
        this.lblCodigo.AutoSize = true;
        this.lblCodigo.Font = new Font("Segoe UI", 9F);
        this.lblCodigo.ForeColor = Color.DimGray;
        //
        // txtCodigo
        //
        this.txtCodigo.Name = "txtCodigo";
        this.txtCodigo.Location = new Point(16, 52);
        this.txtCodigo.Size = new Size(200, 27);
        this.txtCodigo.Font = new Font("Segoe UI", 10F);
        this.txtCodigo.ForeColor = Color.Black;
        //
        // lblNome
        //
        this.lblNome.Name = "lblNome";
        this.lblNome.Text = "Nome";
        this.lblNome.Location = new Point(240, 33);
        this.lblNome.AutoSize = true;
        this.lblNome.Font = new Font("Segoe UI", 9F);
        this.lblNome.ForeColor = Color.DimGray;
        //
        // txtNome
        //
        this.txtNome.Name = "txtNome";
        this.txtNome.Location = new Point(240, 52);
        this.txtNome.Size = new Size(330, 27);
        this.txtNome.Font = new Font("Segoe UI", 10F);
        this.txtNome.ForeColor = Color.Black;
        //
        // lblCargaHoraria
        //
        this.lblCargaHoraria.Name = "lblCargaHoraria";
        this.lblCargaHoraria.Text = "Carga horária (h)";
        this.lblCargaHoraria.Location = new Point(16, 88);
        this.lblCargaHoraria.AutoSize = true;
        this.lblCargaHoraria.Font = new Font("Segoe UI", 9F);
        this.lblCargaHoraria.ForeColor = Color.DimGray;
        //
        // nudCargaHoraria
        //
        this.nudCargaHoraria.Name = "nudCargaHoraria";
        this.nudCargaHoraria.Location = new Point(16, 107);
        this.nudCargaHoraria.Size = new Size(120, 27);
        this.nudCargaHoraria.Minimum = 0;
        this.nudCargaHoraria.Maximum = 10000;
        this.nudCargaHoraria.Font = new Font("Segoe UI", 10F);
        this.nudCargaHoraria.ForeColor = Color.Black;
        //
        // btnNovo
        //
        this.btnNovo.Name = "btnNovo";
        this.btnNovo.Text = "Novo";
        this.btnNovo.Location = new Point(600, 50);
        this.btnNovo.Size = new Size(90, 32);
        this.btnNovo.BackColor = Color.FromArgb(221, 235, 247);
        this.btnNovo.FlatStyle = FlatStyle.Flat;
        this.btnNovo.ForeColor = Color.Black;
        this.btnNovo.Font = new Font("Segoe UI", 9F);
        this.btnNovo.UseVisualStyleBackColor = false;
        //
        // btnSalvar
        //
        this.btnSalvar.Name = "btnSalvar";
        this.btnSalvar.Text = "Salvar";
        this.btnSalvar.Location = new Point(600, 88);
        this.btnSalvar.Size = new Size(90, 32);
        this.btnSalvar.BackColor = Color.FromArgb(220, 240, 224);
        this.btnSalvar.FlatStyle = FlatStyle.Flat;
        this.btnSalvar.ForeColor = Color.Black;
        this.btnSalvar.Font = new Font("Segoe UI", 9F);
        this.btnSalvar.UseVisualStyleBackColor = false;
        //
        // btnExcluir
        //
        this.btnExcluir.Name = "btnExcluir";
        this.btnExcluir.Text = "Excluir";
        this.btnExcluir.Location = new Point(600, 126);
        this.btnExcluir.Size = new Size(90, 32);
        this.btnExcluir.BackColor = Color.FromArgb(250, 224, 224);
        this.btnExcluir.FlatStyle = FlatStyle.Flat;
        this.btnExcluir.ForeColor = Color.Black;
        this.btnExcluir.Font = new Font("Segoe UI", 9F);
        this.btnExcluir.UseVisualStyleBackColor = false;
        //
        // lblTitulo
        //
        this.lblTitulo.Name = "lblTitulo";
        this.lblTitulo.Text = "Cadastro de disciplinas";
        this.lblTitulo.Dock = DockStyle.Top;
        this.lblTitulo.Size = new Size(868, 40);
        this.lblTitulo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        this.lblTitulo.ForeColor = Color.FromArgb(31, 78, 121);
        //
        // FormDisciplinas
        //
        this.ClientSize = new Size(900, 650);
        this.Controls.Add(this.pnlConteudo);
        this.Name = "FormDisciplinas";
        this.Text = "Gerenciamento Escolar - Disciplinas";
    }

    private Panel pnlConteudo;
    private DataGridView dgvDisciplinas;
    private DataGridViewTextBoxColumn colCodigo;
    private DataGridViewTextBoxColumn colDisciplina;
    private DataGridViewTextBoxColumn colCargaHoraria;
    private Label lblRegistros;
    private GroupBox grpDados;
    private Label lblCodigo;
    private TextBox txtCodigo;
    private Label lblNome;
    private TextBox txtNome;
    private Label lblCargaHoraria;
    private NumericUpDown nudCargaHoraria;
    private Button btnNovo;
    private Button btnSalvar;
    private Button btnExcluir;
    private Label lblTitulo;
}