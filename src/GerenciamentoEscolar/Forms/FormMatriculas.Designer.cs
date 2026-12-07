#nullable disable
using System.Drawing;
using System.Windows.Forms;

namespace GerenciamentoEscolar;

partial class FormMatriculas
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
        this.tlpGrupos = new TableLayoutPanel();
        this.grpAlunos = new GroupBox();
        this.pnlMeioAlunos = new Panel();
        this.lstAlunos = new ListBox();
        this.pnlRodapeAlunos = new Panel();
        this.btnRemoverAlunos = new Button();
        this.pnlTopoAlunos = new Panel();
        this.cboAlunos = new ComboBox();
        this.btnIncluirAlunos = new Button();
        this.grpProfessores = new GroupBox();
        this.pnlMeioProfessores = new Panel();
        this.lstProfessores = new ListBox();
        this.pnlRodapeProfessores = new Panel();
        this.btnRemoverProfessores = new Button();
        this.pnlTopoProfessores = new Panel();
        this.cboProfessores = new ComboBox();
        this.btnIncluirProfessores = new Button();
        this.grpDisciplina = new GroupBox();
        this.pnlDisciplina = new Panel();
        this.cboDisciplina = new ComboBox();
        this.lblTitulo = new Label();
        //
        // pnlConteudo
        //
        this.pnlConteudo.Name = "pnlConteudo";
        this.pnlConteudo.Dock = DockStyle.Fill;
        this.pnlConteudo.Padding = new Padding(16);
        this.pnlConteudo.BackColor = Color.FromArgb(240, 244, 248);
        this.pnlConteudo.Controls.Add(this.tlpGrupos);
        this.pnlConteudo.Controls.Add(this.grpDisciplina);
        this.pnlConteudo.Controls.Add(this.lblTitulo);
        //
        // tlpGrupos
        //
        this.tlpGrupos.Name = "tlpGrupos";
        this.tlpGrupos.Dock = DockStyle.Fill;
        this.tlpGrupos.ColumnCount = 2;
        this.tlpGrupos.RowCount = 1;
        this.tlpGrupos.Padding = new Padding(0, 10, 0, 0);
        this.tlpGrupos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        this.tlpGrupos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        this.tlpGrupos.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        this.tlpGrupos.Controls.Add(this.grpAlunos, 0, 0);
        this.tlpGrupos.Controls.Add(this.grpProfessores, 1, 0);
        //
        // grpAlunos
        //
        this.grpAlunos.Name = "grpAlunos";
        this.grpAlunos.Text = "Alunos matriculados";
        this.grpAlunos.Dock = DockStyle.Fill;
        this.grpAlunos.Margin = new Padding(0, 0, 8, 0);
        this.grpAlunos.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        this.grpAlunos.ForeColor = Color.FromArgb(31, 78, 121);
        this.grpAlunos.Controls.Add(this.pnlMeioAlunos);
        this.grpAlunos.Controls.Add(this.pnlRodapeAlunos);
        this.grpAlunos.Controls.Add(this.pnlTopoAlunos);
        //
        // pnlMeioAlunos
        //
        this.pnlMeioAlunos.Name = "pnlMeioAlunos";
        this.pnlMeioAlunos.Dock = DockStyle.Fill;
        this.pnlMeioAlunos.Padding = new Padding(8, 0, 8, 0);
        this.pnlMeioAlunos.Controls.Add(this.lstAlunos);
        //
        // lstAlunos
        //
        this.lstAlunos.Name = "lstAlunos";
        this.lstAlunos.Dock = DockStyle.Fill;
        this.lstAlunos.FormattingEnabled = true;
        this.lstAlunos.Font = new Font("Segoe UI", 10F);
        this.lstAlunos.ForeColor = Color.Black;
        //
        // pnlRodapeAlunos
        //
        this.pnlRodapeAlunos.Name = "pnlRodapeAlunos";
        this.pnlRodapeAlunos.Dock = DockStyle.Bottom;
        this.pnlRodapeAlunos.Size = new Size(100, 44);
        this.pnlRodapeAlunos.Controls.Add(this.btnRemoverAlunos);
        //
        // btnRemoverAlunos
        //
        this.btnRemoverAlunos.Name = "btnRemoverAlunos";
        this.btnRemoverAlunos.Text = "Remover selecionado";
        this.btnRemoverAlunos.Location = new Point(8, 6);
        this.btnRemoverAlunos.Size = new Size(170, 32);
        this.btnRemoverAlunos.BackColor = Color.FromArgb(250, 224, 224);
        this.btnRemoverAlunos.FlatStyle = FlatStyle.Flat;
        this.btnRemoverAlunos.ForeColor = Color.Black;
        this.btnRemoverAlunos.Font = new Font("Segoe UI", 9F);
        this.btnRemoverAlunos.UseVisualStyleBackColor = false;
        //
        // pnlTopoAlunos
        //
        this.pnlTopoAlunos.Name = "pnlTopoAlunos";
        this.pnlTopoAlunos.Dock = DockStyle.Top;
        this.pnlTopoAlunos.Size = new Size(100, 48);
        this.pnlTopoAlunos.Controls.Add(this.cboAlunos);
        this.pnlTopoAlunos.Controls.Add(this.btnIncluirAlunos);
        //
        // cboAlunos
        //
        this.cboAlunos.Name = "cboAlunos";
        this.cboAlunos.Location = new Point(8, 10);
        this.cboAlunos.Size = new Size(230, 29);
        this.cboAlunos.DropDownStyle = ComboBoxStyle.DropDownList;
        this.cboAlunos.Font = new Font("Segoe UI", 10F);
        this.cboAlunos.ForeColor = Color.Black;
        //
        // btnIncluirAlunos
        //
        this.btnIncluirAlunos.Name = "btnIncluirAlunos";
        this.btnIncluirAlunos.Text = "Incluir";
        this.btnIncluirAlunos.Location = new Point(246, 8);
        this.btnIncluirAlunos.Size = new Size(80, 32);
        this.btnIncluirAlunos.BackColor = Color.FromArgb(220, 240, 224);
        this.btnIncluirAlunos.FlatStyle = FlatStyle.Flat;
        this.btnIncluirAlunos.ForeColor = Color.Black;
        this.btnIncluirAlunos.Font = new Font("Segoe UI", 9F);
        this.btnIncluirAlunos.UseVisualStyleBackColor = false;
        //
        // grpProfessores
        //
        this.grpProfessores.Name = "grpProfessores";
        this.grpProfessores.Text = "Professores vinculados";
        this.grpProfessores.Dock = DockStyle.Fill;
        this.grpProfessores.Margin = new Padding(0, 0, 8, 0);
        this.grpProfessores.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        this.grpProfessores.ForeColor = Color.FromArgb(31, 78, 121);
        this.grpProfessores.Controls.Add(this.pnlMeioProfessores);
        this.grpProfessores.Controls.Add(this.pnlRodapeProfessores);
        this.grpProfessores.Controls.Add(this.pnlTopoProfessores);
        //
        // pnlMeioProfessores
        //
        this.pnlMeioProfessores.Name = "pnlMeioProfessores";
        this.pnlMeioProfessores.Dock = DockStyle.Fill;
        this.pnlMeioProfessores.Padding = new Padding(8, 0, 8, 0);
        this.pnlMeioProfessores.Controls.Add(this.lstProfessores);
        //
        // lstProfessores
        //
        this.lstProfessores.Name = "lstProfessores";
        this.lstProfessores.Dock = DockStyle.Fill;
        this.lstProfessores.FormattingEnabled = true;
        this.lstProfessores.Font = new Font("Segoe UI", 10F);
        this.lstProfessores.ForeColor = Color.Black;
        //
        // pnlRodapeProfessores
        //
        this.pnlRodapeProfessores.Name = "pnlRodapeProfessores";
        this.pnlRodapeProfessores.Dock = DockStyle.Bottom;
        this.pnlRodapeProfessores.Size = new Size(100, 44);
        this.pnlRodapeProfessores.Controls.Add(this.btnRemoverProfessores);
        //
        // btnRemoverProfessores
        //
        this.btnRemoverProfessores.Name = "btnRemoverProfessores";
        this.btnRemoverProfessores.Text = "Remover selecionado";
        this.btnRemoverProfessores.Location = new Point(8, 6);
        this.btnRemoverProfessores.Size = new Size(170, 32);
        this.btnRemoverProfessores.BackColor = Color.FromArgb(250, 224, 224);
        this.btnRemoverProfessores.FlatStyle = FlatStyle.Flat;
        this.btnRemoverProfessores.ForeColor = Color.Black;
        this.btnRemoverProfessores.Font = new Font("Segoe UI", 9F);
        this.btnRemoverProfessores.UseVisualStyleBackColor = false;
        //
        // pnlTopoProfessores
        //
        this.pnlTopoProfessores.Name = "pnlTopoProfessores";
        this.pnlTopoProfessores.Dock = DockStyle.Top;
        this.pnlTopoProfessores.Size = new Size(100, 48);
        this.pnlTopoProfessores.Controls.Add(this.cboProfessores);
        this.pnlTopoProfessores.Controls.Add(this.btnIncluirProfessores);
        //
        // cboProfessores
        //
        this.cboProfessores.Name = "cboProfessores";
        this.cboProfessores.Location = new Point(8, 10);
        this.cboProfessores.Size = new Size(230, 29);
        this.cboProfessores.DropDownStyle = ComboBoxStyle.DropDownList;
        this.cboProfessores.Font = new Font("Segoe UI", 10F);
        this.cboProfessores.ForeColor = Color.Black;
        //
        // btnIncluirProfessores
        //
        this.btnIncluirProfessores.Name = "btnIncluirProfessores";
        this.btnIncluirProfessores.Text = "Incluir";
        this.btnIncluirProfessores.Location = new Point(246, 8);
        this.btnIncluirProfessores.Size = new Size(80, 32);
        this.btnIncluirProfessores.BackColor = Color.FromArgb(220, 240, 224);
        this.btnIncluirProfessores.FlatStyle = FlatStyle.Flat;
        this.btnIncluirProfessores.ForeColor = Color.Black;
        this.btnIncluirProfessores.Font = new Font("Segoe UI", 9F);
        this.btnIncluirProfessores.UseVisualStyleBackColor = false;
        //
        // grpDisciplina
        //
        this.grpDisciplina.Name = "grpDisciplina";
        this.grpDisciplina.Text = "Disciplina selecionada";
        this.grpDisciplina.Dock = DockStyle.Top;
        this.grpDisciplina.Size = new Size(868, 70);
        this.grpDisciplina.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        this.grpDisciplina.ForeColor = Color.FromArgb(31, 78, 121);
        this.grpDisciplina.Controls.Add(this.pnlDisciplina);
        //
        // pnlDisciplina
        //
        this.pnlDisciplina.Name = "pnlDisciplina";
        this.pnlDisciplina.Dock = DockStyle.Fill;
        this.pnlDisciplina.Padding = new Padding(12, 8, 12, 0);
        this.pnlDisciplina.Controls.Add(this.cboDisciplina);
        //
        // cboDisciplina
        //
        this.cboDisciplina.Name = "cboDisciplina";
        this.cboDisciplina.DropDownStyle = ComboBoxStyle.DropDownList;
        this.cboDisciplina.Font = new Font("Segoe UI", 10F);
        this.cboDisciplina.ForeColor = Color.Black;
        this.cboDisciplina.Dock = DockStyle.Fill;
        //
        // lblTitulo
        //
        this.lblTitulo.Name = "lblTitulo";
        this.lblTitulo.Text = "Matrículas e vínculos";
        this.lblTitulo.Dock = DockStyle.Top;
        this.lblTitulo.Size = new Size(868, 40);
        this.lblTitulo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        this.lblTitulo.ForeColor = Color.FromArgb(31, 78, 121);
        //
        // FormMatriculas
        //
        this.ClientSize = new Size(900, 650);
        this.Controls.Add(this.pnlConteudo);
        this.Name = "FormMatriculas";
        this.Text = "Gerenciamento Escolar - Matrículas e vínculos";
    }

    private Panel pnlConteudo;
    private TableLayoutPanel tlpGrupos;
    private GroupBox grpAlunos;
    private Panel pnlMeioAlunos;
    private ListBox lstAlunos;
    private Panel pnlRodapeAlunos;
    private Button btnRemoverAlunos;
    private Panel pnlTopoAlunos;
    private ComboBox cboAlunos;
    private Button btnIncluirAlunos;
    private GroupBox grpProfessores;
    private Panel pnlMeioProfessores;
    private ListBox lstProfessores;
    private Panel pnlRodapeProfessores;
    private Button btnRemoverProfessores;
    private Panel pnlTopoProfessores;
    private ComboBox cboProfessores;
    private Button btnIncluirProfessores;
    private GroupBox grpDisciplina;
    private Panel pnlDisciplina;
    private ComboBox cboDisciplina;
    private Label lblTitulo;
}