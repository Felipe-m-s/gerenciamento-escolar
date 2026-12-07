#nullable disable
using System.Drawing;
using System.Windows.Forms;

namespace GerenciamentoEscolar;

partial class FormAlunos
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
        this.dgvAlunos = new DataGridView();
        this.colMatricula = new DataGridViewTextBoxColumn();
        this.colNome = new DataGridViewTextBoxColumn();
        this.colNascimento = new DataGridViewTextBoxColumn();
        this.colEmail = new DataGridViewTextBoxColumn();
        this.lblRegistros = new Label();
        this.grpDados = new GroupBox();
        this.lblNome = new Label();
        this.txtNome = new TextBox();
        this.lblMatricula = new Label();
        this.txtMatricula = new TextBox();
        this.lblNascimento = new Label();
        this.dtpNascimento = new DateTimePicker();
        this.lblEmail = new Label();
        this.txtEmail = new TextBox();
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
        this.pnlConteudo.Controls.Add(this.dgvAlunos);
        this.pnlConteudo.Controls.Add(this.lblRegistros);
        this.pnlConteudo.Controls.Add(this.grpDados);
        this.pnlConteudo.Controls.Add(this.lblTitulo);
        //
        // dgvAlunos
        //
        this.dgvAlunos.Name = "dgvAlunos";
        this.dgvAlunos.Dock = DockStyle.Fill;
        this.dgvAlunos.ReadOnly = true;
        this.dgvAlunos.AllowUserToAddRows = false;
        this.dgvAlunos.AllowUserToDeleteRows = false;
        this.dgvAlunos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        this.dgvAlunos.MultiSelect = false;
        this.dgvAlunos.RowHeadersVisible = false;
        this.dgvAlunos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvAlunos.BackgroundColor = Color.White;
        this.dgvAlunos.BorderStyle = BorderStyle.FixedSingle;
        this.dgvAlunos.Columns.AddRange(new DataGridViewColumn[] { this.colMatricula, this.colNome, this.colNascimento, this.colEmail });
        //
        // colMatricula
        //
        this.colMatricula.Name = "colMatricula";
        this.colMatricula.HeaderText = "Matrícula";
        //
        // colNome
        //
        this.colNome.Name = "colNome";
        this.colNome.HeaderText = "Nome";
        //
        // colNascimento
        //
        this.colNascimento.Name = "colNascimento";
        this.colNascimento.HeaderText = "Data de nascimento";
        //
        // colEmail
        //
        this.colEmail.Name = "colEmail";
        this.colEmail.HeaderText = "E-mail";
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
        this.grpDados.Controls.Add(this.lblNome);
        this.grpDados.Controls.Add(this.txtNome);
        this.grpDados.Controls.Add(this.lblMatricula);
        this.grpDados.Controls.Add(this.txtMatricula);
        this.grpDados.Controls.Add(this.lblNascimento);
        this.grpDados.Controls.Add(this.dtpNascimento);
        this.grpDados.Controls.Add(this.lblEmail);
        this.grpDados.Controls.Add(this.txtEmail);
        this.grpDados.Controls.Add(this.btnNovo);
        this.grpDados.Controls.Add(this.btnSalvar);
        this.grpDados.Controls.Add(this.btnExcluir);
        //
        // lblNome
        //
        this.lblNome.Name = "lblNome";
        this.lblNome.Text = "Nome";
        this.lblNome.Location = new Point(16, 33);
        this.lblNome.AutoSize = true;
        this.lblNome.Font = new Font("Segoe UI", 9F);
        this.lblNome.ForeColor = Color.DimGray;
        //
        // txtNome
        //
        this.txtNome.Name = "txtNome";
        this.txtNome.Location = new Point(16, 52);
        this.txtNome.Size = new Size(330, 27);
        this.txtNome.Font = new Font("Segoe UI", 10F);
        this.txtNome.ForeColor = Color.Black;
        //
        // lblMatricula
        //
        this.lblMatricula.Name = "lblMatricula";
        this.lblMatricula.Text = "Matrícula";
        this.lblMatricula.Location = new Point(370, 33);
        this.lblMatricula.AutoSize = true;
        this.lblMatricula.Font = new Font("Segoe UI", 9F);
        this.lblMatricula.ForeColor = Color.DimGray;
        //
        // txtMatricula
        //
        this.txtMatricula.Name = "txtMatricula";
        this.txtMatricula.Location = new Point(370, 52);
        this.txtMatricula.Size = new Size(200, 27);
        this.txtMatricula.Font = new Font("Segoe UI", 10F);
        this.txtMatricula.ForeColor = Color.Black;
        //
        // lblNascimento
        //
        this.lblNascimento.Name = "lblNascimento";
        this.lblNascimento.Text = "Data de nascimento";
        this.lblNascimento.Location = new Point(16, 88);
        this.lblNascimento.AutoSize = true;
        this.lblNascimento.Font = new Font("Segoe UI", 9F);
        this.lblNascimento.ForeColor = Color.DimGray;
        //
        // dtpNascimento
        //
        this.dtpNascimento.Name = "dtpNascimento";
        this.dtpNascimento.Location = new Point(16, 107);
        this.dtpNascimento.Size = new Size(160, 27);
        this.dtpNascimento.Format = DateTimePickerFormat.Short;
        this.dtpNascimento.Font = new Font("Segoe UI", 10F);
        this.dtpNascimento.ForeColor = Color.Black;
        //
        // lblEmail
        //
        this.lblEmail.Name = "lblEmail";
        this.lblEmail.Text = "E-mail";
        this.lblEmail.Location = new Point(200, 88);
        this.lblEmail.AutoSize = true;
        this.lblEmail.Font = new Font("Segoe UI", 9F);
        this.lblEmail.ForeColor = Color.DimGray;
        //
        // txtEmail
        //
        this.txtEmail.Name = "txtEmail";
        this.txtEmail.Location = new Point(200, 107);
        this.txtEmail.Size = new Size(370, 27);
        this.txtEmail.Font = new Font("Segoe UI", 10F);
        this.txtEmail.ForeColor = Color.Black;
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
        this.lblTitulo.Text = "Cadastro de alunos";
        this.lblTitulo.Dock = DockStyle.Top;
        this.lblTitulo.Size = new Size(868, 40);
        this.lblTitulo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        this.lblTitulo.ForeColor = Color.FromArgb(31, 78, 121);
        //
        // FormAlunos
        //
        this.ClientSize = new Size(900, 650);
        this.Controls.Add(this.pnlConteudo);
        this.Name = "FormAlunos";
        this.Text = "Gerenciamento Escolar - Alunos";
    }

    private Panel pnlConteudo;
    private DataGridView dgvAlunos;
    private DataGridViewTextBoxColumn colMatricula;
    private DataGridViewTextBoxColumn colNome;
    private DataGridViewTextBoxColumn colNascimento;
    private DataGridViewTextBoxColumn colEmail;
    private Label lblRegistros;
    private GroupBox grpDados;
    private Label lblNome;
    private TextBox txtNome;
    private Label lblMatricula;
    private TextBox txtMatricula;
    private Label lblNascimento;
    private DateTimePicker dtpNascimento;
    private Label lblEmail;
    private TextBox txtEmail;
    private Button btnNovo;
    private Button btnSalvar;
    private Button btnExcluir;
    private Label lblTitulo;
}