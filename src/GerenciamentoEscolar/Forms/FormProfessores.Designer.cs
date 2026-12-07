#nullable disable
using System.Drawing;
using System.Windows.Forms;

namespace GerenciamentoEscolar;

partial class FormProfessores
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
        this.dgvProfessores = new DataGridView();
        this.colIdentificacao = new DataGridViewTextBoxColumn();
        this.colNome = new DataGridViewTextBoxColumn();
        this.colEmail = new DataGridViewTextBoxColumn();
        this.colArea = new DataGridViewTextBoxColumn();
        this.lblRegistros = new Label();
        this.grpDados = new GroupBox();
        this.lblNome = new Label();
        this.txtNome = new TextBox();
        this.lblIdentificacao = new Label();
        this.txtIdentificacao = new TextBox();
        this.lblEmail = new Label();
        this.txtEmail = new TextBox();
        this.lblArea = new Label();
        this.txtArea = new TextBox();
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
        this.pnlConteudo.Controls.Add(this.dgvProfessores);
        this.pnlConteudo.Controls.Add(this.lblRegistros);
        this.pnlConteudo.Controls.Add(this.grpDados);
        this.pnlConteudo.Controls.Add(this.lblTitulo);
        //
        // dgvProfessores
        //
        this.dgvProfessores.Name = "dgvProfessores";
        this.dgvProfessores.Dock = DockStyle.Fill;
        this.dgvProfessores.ReadOnly = true;
        this.dgvProfessores.AllowUserToAddRows = false;
        this.dgvProfessores.AllowUserToDeleteRows = false;
        this.dgvProfessores.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        this.dgvProfessores.MultiSelect = false;
        this.dgvProfessores.RowHeadersVisible = false;
        this.dgvProfessores.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvProfessores.BackgroundColor = Color.White;
        this.dgvProfessores.BorderStyle = BorderStyle.FixedSingle;
        this.dgvProfessores.Columns.AddRange(new DataGridViewColumn[] { this.colIdentificacao, this.colNome, this.colEmail, this.colArea });
        //
        // colIdentificacao
        //
        this.colIdentificacao.Name = "colIdentificacao";
        this.colIdentificacao.HeaderText = "Identificação funcional";
        //
        // colNome
        //
        this.colNome.Name = "colNome";
        this.colNome.HeaderText = "Nome";
        //
        // colEmail
        //
        this.colEmail.Name = "colEmail";
        this.colEmail.HeaderText = "E-mail";
        //
        // colArea
        //
        this.colArea.Name = "colArea";
        this.colArea.HeaderText = "Área de atuação";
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
        this.grpDados.Controls.Add(this.lblIdentificacao);
        this.grpDados.Controls.Add(this.txtIdentificacao);
        this.grpDados.Controls.Add(this.lblEmail);
        this.grpDados.Controls.Add(this.txtEmail);
        this.grpDados.Controls.Add(this.lblArea);
        this.grpDados.Controls.Add(this.txtArea);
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
        // lblIdentificacao
        //
        this.lblIdentificacao.Name = "lblIdentificacao";
        this.lblIdentificacao.Text = "Identificação funcional";
        this.lblIdentificacao.Location = new Point(370, 33);
        this.lblIdentificacao.AutoSize = true;
        this.lblIdentificacao.Font = new Font("Segoe UI", 9F);
        this.lblIdentificacao.ForeColor = Color.DimGray;
        //
        // txtIdentificacao
        //
        this.txtIdentificacao.Name = "txtIdentificacao";
        this.txtIdentificacao.Location = new Point(370, 52);
        this.txtIdentificacao.Size = new Size(200, 27);
        this.txtIdentificacao.Font = new Font("Segoe UI", 10F);
        this.txtIdentificacao.ForeColor = Color.Black;
        //
        // lblEmail
        //
        this.lblEmail.Name = "lblEmail";
        this.lblEmail.Text = "E-mail";
        this.lblEmail.Location = new Point(16, 88);
        this.lblEmail.AutoSize = true;
        this.lblEmail.Font = new Font("Segoe UI", 9F);
        this.lblEmail.ForeColor = Color.DimGray;
        //
        // txtEmail
        //
        this.txtEmail.Name = "txtEmail";
        this.txtEmail.Location = new Point(16, 107);
        this.txtEmail.Size = new Size(330, 27);
        this.txtEmail.Font = new Font("Segoe UI", 10F);
        this.txtEmail.ForeColor = Color.Black;
        //
        // lblArea
        //
        this.lblArea.Name = "lblArea";
        this.lblArea.Text = "Área de atuação";
        this.lblArea.Location = new Point(370, 88);
        this.lblArea.AutoSize = true;
        this.lblArea.Font = new Font("Segoe UI", 9F);
        this.lblArea.ForeColor = Color.DimGray;
        //
        // txtArea
        //
        this.txtArea.Name = "txtArea";
        this.txtArea.Location = new Point(370, 107);
        this.txtArea.Size = new Size(200, 27);
        this.txtArea.Font = new Font("Segoe UI", 10F);
        this.txtArea.ForeColor = Color.Black;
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
        this.lblTitulo.Text = "Cadastro de professores";
        this.lblTitulo.Dock = DockStyle.Top;
        this.lblTitulo.Size = new Size(868, 40);
        this.lblTitulo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        this.lblTitulo.ForeColor = Color.FromArgb(31, 78, 121);
        //
        // FormProfessores
        //
        this.ClientSize = new Size(900, 650);
        this.Controls.Add(this.pnlConteudo);
        this.Name = "FormProfessores";
        this.Text = "Gerenciamento Escolar - Professores";
    }

    private Panel pnlConteudo;
    private DataGridView dgvProfessores;
    private DataGridViewTextBoxColumn colIdentificacao;
    private DataGridViewTextBoxColumn colNome;
    private DataGridViewTextBoxColumn colEmail;
    private DataGridViewTextBoxColumn colArea;
    private Label lblRegistros;
    private GroupBox grpDados;
    private Label lblNome;
    private TextBox txtNome;
    private Label lblIdentificacao;
    private TextBox txtIdentificacao;
    private Label lblEmail;
    private TextBox txtEmail;
    private Label lblArea;
    private TextBox txtArea;
    private Button btnNovo;
    private Button btnSalvar;
    private Button btnExcluir;
    private Label lblTitulo;
}