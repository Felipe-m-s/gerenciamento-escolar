namespace GerenciamentoEscolar.Forms
{
    partial class BaseForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTituloTela = new System.Windows.Forms.Label();
            this.flpMenu = new System.Windows.Forms.FlowLayoutPanel();
            this.btnMenuInicio = new System.Windows.Forms.Button();
            this.btnMenuAlunos = new System.Windows.Forms.Button();
            this.btnMenuProfessores = new System.Windows.Forms.Button();
            this.btnMenuDisciplinas = new System.Windows.Forms.Button();
            this.btnMenuMatriculas = new System.Windows.Forms.Button();
            this.btnMenuRelatorios = new System.Windows.Forms.Button();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.stlEstado = new System.Windows.Forms.ToolStripStatusLabel();
            this.stlQuantidade = new System.Windows.Forms.ToolStripStatusLabel();
            this.pnlHeader.SuspendLayout();
            this.flpMenu.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(79)))), ((int)(((byte)(114)))));
            this.pnlHeader.Controls.Add(this.lblTituloTela);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Padding = new System.Windows.Forms.Padding(14, 0, 14, 0);
            this.pnlHeader.Size = new System.Drawing.Size(900, 48);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblTituloTela
            // 
            this.lblTituloTela.AutoSize = true;
            this.lblTituloTela.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblTituloTela.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTituloTela.ForeColor = System.Drawing.Color.White;
            this.lblTituloTela.Location = new System.Drawing.Point(14, 0);
            this.lblTituloTela.Name = "lblTituloTela";
            this.lblTituloTela.Size = new System.Drawing.Size(296, 25);
            this.lblTituloTela.TabIndex = 0;
            this.lblTituloTela.Text = "Sistema de Gerenciamento Escolar";
            this.lblTituloTela.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // flpMenu
            // 
            this.flpMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(247)))));
            this.flpMenu.Controls.Add(this.btnMenuInicio);
            this.flpMenu.Controls.Add(this.btnMenuAlunos);
            this.flpMenu.Controls.Add(this.btnMenuProfessores);
            this.flpMenu.Controls.Add(this.btnMenuDisciplinas);
            this.flpMenu.Controls.Add(this.btnMenuMatriculas);
            this.flpMenu.Controls.Add(this.btnMenuRelatorios);
            this.flpMenu.Dock = System.Windows.Forms.DockStyle.Top;
            this.flpMenu.Location = new System.Drawing.Point(0, 48);
            this.flpMenu.Name = "flpMenu";
            this.flpMenu.Padding = new System.Windows.Forms.Padding(12, 6, 12, 6);
            this.flpMenu.Size = new System.Drawing.Size(900, 44);
            this.flpMenu.TabIndex = 1;
            // 
            // btnMenuInicio
            // 
            this.btnMenuInicio.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenuInicio.Name = "btnMenuInicio";
            this.btnMenuInicio.Size = new System.Drawing.Size(105, 30);
            this.btnMenuInicio.TabIndex = 0;
            this.btnMenuInicio.Text = "Início";
            this.btnMenuInicio.UseVisualStyleBackColor = true;
            this.btnMenuInicio.Click += new System.EventHandler(this.MenuButton_Click);
            // 
            // btnMenuAlunos
            // 
            this.btnMenuAlunos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenuAlunos.Name = "btnMenuAlunos";
            this.btnMenuAlunos.Size = new System.Drawing.Size(105, 30);
            this.btnMenuAlunos.TabIndex = 1;
            this.btnMenuAlunos.Text = "Alunos";
            this.btnMenuAlunos.UseVisualStyleBackColor = true;
            this.btnMenuAlunos.Click += new System.EventHandler(this.MenuButton_Click);
            // 
            // btnMenuProfessores
            // 
            this.btnMenuProfessores.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenuProfessores.Name = "btnMenuProfessores";
            this.btnMenuProfessores.Size = new System.Drawing.Size(115, 30);
            this.btnMenuProfessores.TabIndex = 2;
            this.btnMenuProfessores.Text = "Professores";
            this.btnMenuProfessores.UseVisualStyleBackColor = true;
            this.btnMenuProfessores.Click += new System.EventHandler(this.MenuButton_Click);
            // 
            // btnMenuDisciplinas
            // 
            this.btnMenuDisciplinas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenuDisciplinas.Name = "btnMenuDisciplinas";
            this.btnMenuDisciplinas.Size = new System.Drawing.Size(115, 30);
            this.btnMenuDisciplinas.TabIndex = 3;
            this.btnMenuDisciplinas.Text = "Disciplinas";
            this.btnMenuDisciplinas.UseVisualStyleBackColor = true;
            this.btnMenuDisciplinas.Click += new System.EventHandler(this.MenuButton_Click);
            // 
            // btnMenuMatriculas
            // 
            this.btnMenuMatriculas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenuMatriculas.Name = "btnMenuMatriculas";
            this.btnMenuMatriculas.Size = new System.Drawing.Size(115, 30);
            this.btnMenuMatriculas.TabIndex = 4;
            this.btnMenuMatriculas.Text = "Matrículas";
            this.btnMenuMatriculas.UseVisualStyleBackColor = true;
            this.btnMenuMatriculas.Click += new System.EventHandler(this.MenuButton_Click);
            // 
            // btnMenuRelatorios
            // 
            this.btnMenuRelatorios.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenuRelatorios.Name = "btnMenuRelatorios";
            this.btnMenuRelatorios.Size = new System.Drawing.Size(115, 30);
            this.btnMenuRelatorios.TabIndex = 5;
            this.btnMenuRelatorios.Text = "Relatórios";
            this.btnMenuRelatorios.UseVisualStyleBackColor = true;
            this.btnMenuRelatorios.Click += new System.EventHandler(this.MenuButton_Click);
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.stlEstado,
                this.stlQuantidade});
            this.statusStrip1.Location = new System.Drawing.Point(0, 578);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(900, 22);
            this.statusStrip1.TabIndex = 3;
            // 
            // stlEstado
            // 
            this.stlEstado.Name = "stlEstado";
            this.stlEstado.Spring = true;
            this.stlEstado.Text = "Pronto";
            this.stlEstado.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // stlQuantidade
            // 
            this.stlQuantidade.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left;
            this.stlQuantidade.Name = "stlQuantidade";
            this.stlQuantidade.Text = "";
            // 
            // BaseForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.flpMenu);
            this.Controls.Add(this.pnlHeader);
            this.Name = "BaseForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gerenciamento Escolar";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.flpMenu.ResumeLayout(false);
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        protected System.Windows.Forms.Panel pnlHeader;
        protected System.Windows.Forms.Label lblTituloTela;
        protected System.Windows.Forms.FlowLayoutPanel flpMenu;
        protected System.Windows.Forms.Button btnMenuInicio;
        protected System.Windows.Forms.Button btnMenuAlunos;
        protected System.Windows.Forms.Button btnMenuProfessores;
        protected System.Windows.Forms.Button btnMenuDisciplinas;
        protected System.Windows.Forms.Button btnMenuMatriculas;
        protected System.Windows.Forms.Button btnMenuRelatorios;
        protected System.Windows.Forms.StatusStrip statusStrip1;
        protected System.Windows.Forms.ToolStripStatusLabel stlEstado;
        protected System.Windows.Forms.ToolStripStatusLabel stlQuantidade;
    }
}