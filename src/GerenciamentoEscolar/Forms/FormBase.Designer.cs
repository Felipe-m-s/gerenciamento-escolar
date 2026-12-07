#nullable disable
using System.Drawing;
using System.Windows.Forms;

namespace GerenciamentoEscolar;

partial class FormBase
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.menuPrincipal = new MenuStrip();
        this.itemInicio = new ToolStripMenuItem();
        this.itemAlunos = new ToolStripMenuItem();
        this.itemProfessores = new ToolStripMenuItem();
        this.itemDisciplinas = new ToolStripMenuItem();
        this.itemMatriculas = new ToolStripMenuItem();
        this.itemRelatorios = new ToolStripMenuItem();
        //
        // menuPrincipal
        //
        this.menuPrincipal.Name = "menuPrincipal";
        this.menuPrincipal.Items.AddRange(new ToolStripItem[] { this.itemInicio, this.itemAlunos, this.itemProfessores, this.itemDisciplinas, this.itemMatriculas, this.itemRelatorios });
        //
        // itemInicio
        //
        this.itemInicio.Name = "itemInicio";
        this.itemInicio.Text = "Início";
        this.itemInicio.Click += new System.EventHandler(this.itemInicio_Click);
        //
        // itemAlunos
        //
        this.itemAlunos.Name = "itemAlunos";
        this.itemAlunos.Text = "Alunos";
        this.itemAlunos.Click += new System.EventHandler(this.itemAlunos_Click);
        //
        // itemProfessores
        //
        this.itemProfessores.Name = "itemProfessores";
        this.itemProfessores.Text = "Professores";
        this.itemProfessores.Click += new System.EventHandler(this.itemProfessores_Click);
        //
        // itemDisciplinas
        //
        this.itemDisciplinas.Name = "itemDisciplinas";
        this.itemDisciplinas.Text = "Disciplinas";
        this.itemDisciplinas.Click += new System.EventHandler(this.itemDisciplinas_Click);
        //
        // itemMatriculas
        //
        this.itemMatriculas.Name = "itemMatriculas";
        this.itemMatriculas.Text = "Matrículas e vínculos";
        this.itemMatriculas.Click += new System.EventHandler(this.itemMatriculas_Click);
        //
        // itemRelatorios
        //
        this.itemRelatorios.Name = "itemRelatorios";
        this.itemRelatorios.Text = "Relatórios";
        this.itemRelatorios.Click += new System.EventHandler(this.itemRelatorios_Click);
        //
        // FormBase
        //
        this.ClientSize = new Size(900, 650);
        this.Controls.Add(this.menuPrincipal);
        this.Font = new Font("Segoe UI", 10F);
        this.MainMenuStrip = this.menuPrincipal;
        this.MinimumSize = new Size(900, 650);
        this.Name = "FormBase";
        this.StartPosition = FormStartPosition.CenterScreen;
    }

    private MenuStrip menuPrincipal;
    private ToolStripMenuItem itemInicio;
    private ToolStripMenuItem itemAlunos;
    private ToolStripMenuItem itemProfessores;
    private ToolStripMenuItem itemDisciplinas;
    private ToolStripMenuItem itemMatriculas;
    private ToolStripMenuItem itemRelatorios;
}