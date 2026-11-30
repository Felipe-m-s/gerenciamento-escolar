namespace GerenciamentoEscolar.Forms
{
    partial class FrmInicio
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
            this.tlpPrincipal = new System.Windows.Forms.TableLayoutPanel();
            this.gbVisaoGeral = new System.Windows.Forms.GroupBox();
            this.tlpCards = new System.Windows.Forms.TableLayoutPanel();
            this.pnlCardAlunos = new System.Windows.Forms.Panel();
            this.lblTituloAlunos = new System.Windows.Forms.Label();
            this.lblTotalAlunos = new System.Windows.Forms.Label();
            this.pnlCardProfessores = new System.Windows.Forms.Panel();
            this.lblTituloProfessores = new System.Windows.Forms.Label();
            this.lblTotalProfessores = new System.Windows.Forms.Label();
            this.pnlCardDisciplinas = new System.Windows.Forms.Panel();
            this.lblTituloDisciplinas = new System.Windows.Forms.Label();
            this.lblTotalDisciplinas = new System.Windows.Forms.Label();
            this.gbAcessoRapido = new System.Windows.Forms.GroupBox();
            this.flpAcessoRapido = new System.Windows.Forms.FlowLayoutPanel();
            this.btnRapidoAluno = new System.Windows.Forms.Button();
            this.btnRapidoProfessor = new System.Windows.Forms.Button();
            this.btnRapidoDisciplina = new System.Windows.Forms.Button();
            this.btnRapidoMatriculas = new System.Windows.Forms.Button();
            this.btnRapidoRelatorios = new System.Windows.Forms.Button();
            this.tlpPrincipal.SuspendLayout();
            this.gbVisaoGeral.SuspendLayout();
            this.tlpCards.SuspendLayout();
            this.pnlCardAlunos.SuspendLayout();
            this.pnlCardProfessores.SuspendLayout();
            this.pnlCardDisciplinas.SuspendLayout();
            this.gbAcessoRapido.SuspendLayout();
            this.flpAcessoRapido.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlpPrincipal
            // 
            this.tlpPrincipal.ColumnCount = 1;
            this.tlpPrincipal.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpPrincipal.Controls.Add(this.gbVisaoGeral, 0, 0);
            this.tlpPrincipal.Controls.Add(this.gbAcessoRapido, 0, 1);
            this.tlpPrincipal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpPrincipal.Location = new System.Drawing.Point(0, 92);
            this.tlpPrincipal.Name = "tlpPrincipal";
            this.tlpPrincipal.Padding = new System.Windows.Forms.Padding(12);
            this.tlpPrincipal.RowCount = 2;
            this.tlpPrincipal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tlpPrincipal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpPrincipal.Size = new System.Drawing.Size(900, 486);
            this.tlpPrincipal.TabIndex = 2;
            // 
            // gbVisaoGeral
            // 
            this.gbVisaoGeral.Controls.Add(this.tlpCards);
            this.gbVisaoGeral.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbVisaoGeral.Name = "gbVisaoGeral";
            this.gbVisaoGeral.TabIndex = 0;
            this.gbVisaoGeral.TabStop = false;
            this.gbVisaoGeral.Text = "Visão geral";
            // 
            // tlpCards
            // 
            this.tlpCards.ColumnCount = 3;
            this.tlpCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpCards.Controls.Add(this.pnlCardAlunos, 0, 0);
            this.tlpCards.Controls.Add(this.pnlCardProfessores, 1, 0);
            this.tlpCards.Controls.Add(this.pnlCardDisciplinas, 2, 0);
            this.tlpCards.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpCards.Name = "tlpCards";
            this.tlpCards.Padding = new System.Windows.Forms.Padding(8);
            this.tlpCards.RowCount = 1;
            this.tlpCards.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpCards.TabIndex = 0;
            // 
            // pnlCardAlunos
            // 
            this.pnlCardAlunos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(245)))), ((int)(((byte)(251)))));
            this.pnlCardAlunos.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCardAlunos.Controls.Add(this.lblTotalAlunos);
            this.pnlCardAlunos.Controls.Add(this.lblTituloAlunos);
            this.pnlCardAlunos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCardAlunos.Margin = new System.Windows.Forms.Padding(6);
            this.pnlCardAlunos.Name = "pnlCardAlunos";
            this.pnlCardAlunos.Padding = new System.Windows.Forms.Padding(12);
            this.pnlCardAlunos.TabIndex = 0;
            // 
            // lblTituloAlunos
            // 
            this.lblTituloAlunos.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTituloAlunos.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTituloAlunos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(109)))), ((int)(((byte)(126)))));
            this.lblTituloAlunos.Name = "lblTituloAlunos";
            this.lblTituloAlunos.Size = new System.Drawing.Size(242, 20);
            this.lblTituloAlunos.TabIndex = 0;
            this.lblTituloAlunos.Text = "ALUNOS";
            // 
            // lblTotalAlunos
            // 
            this.lblTotalAlunos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTotalAlunos.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblTotalAlunos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(79)))), ((int)(((byte)(114)))));
            this.lblTotalAlunos.Name = "lblTotalAlunos";
            this.lblTotalAlunos.TabIndex = 1;
            this.lblTotalAlunos.Text = "0";
            this.lblTotalAlunos.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlCardProfessores
            // 
            this.pnlCardProfessores.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(245)))), ((int)(((byte)(251)))));
            this.pnlCardProfessores.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCardProfessores.Controls.Add(this.lblTotalProfessores);
            this.pnlCardProfessores.Controls.Add(this.lblTituloProfessores);
            this.pnlCardProfessores.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCardProfessores.Margin = new System.Windows.Forms.Padding(6);
            this.pnlCardProfessores.Name = "pnlCardProfessores";
            this.pnlCardProfessores.Padding = new System.Windows.Forms.Padding(12);
            this.pnlCardProfessores.TabIndex = 1;
            // 
            // lblTituloProfessores
            // 
            this.lblTituloProfessores.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTituloProfessores.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTituloProfessores.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(109)))), ((int)(((byte)(126)))));
            this.lblTituloProfessores.Name = "lblTituloProfessores";
            this.lblTituloProfessores.Size = new System.Drawing.Size(242, 20);
            this.lblTituloProfessores.TabIndex = 0;
            this.lblTituloProfessores.Text = "PROFESSORES";
            // 
            // lblTotalProfessores
            // 
            this.lblTotalProfessores.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTotalProfessores.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblTotalProfessores.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(79)))), ((int)(((byte)(114)))));
            this.lblTotalProfessores.Name = "lblTotalProfessores";
            this.lblTotalProfessores.TabIndex = 1;
            this.lblTotalProfessores.Text = "0";
            this.lblTotalProfessores.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlCardDisciplinas
            // 
            this.pnlCardDisciplinas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(245)))), ((int)(((byte)(251)))));
            this.pnlCardDisciplinas.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCardDisciplinas.Controls.Add(this.lblTotalDisciplinas);
            this.pnlCardDisciplinas.Controls.Add(this.lblTituloDisciplinas);
            this.pnlCardDisciplinas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCardDisciplinas.Margin = new System.Windows.Forms.Padding(6);
            this.pnlCardDisciplinas.Name = "pnlCardDisciplinas";
            this.pnlCardDisciplinas.Padding = new System.Windows.Forms.Padding(12);
            this.pnlCardDisciplinas.TabIndex = 2;
            // 
            // lblTituloDisciplinas
            // 
            this.lblTituloDisciplinas.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTituloDisciplinas.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTituloDisciplinas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(109)))), ((int)(((byte)(126)))));
            this.lblTituloDisciplinas.Name = "lblTituloDisciplinas";
            this.lblTituloDisciplinas.Size = new System.Drawing.Size(242, 20);
            this.lblTituloDisciplinas.TabIndex = 0;
            this.lblTituloDisciplinas.Text = "DISCIPLINAS";
            // 
            // lblTotalDisciplinas
            // 
            this.lblTotalDisciplinas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTotalDisciplinas.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblTotalDisciplinas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(79)))), ((int)(((byte)(114)))));
            this.lblTotalDisciplinas.Name = "lblTotalDisciplinas";
            this.lblTotalDisciplinas.TabIndex = 1;
            this.lblTotalDisciplinas.Text = "0";
            this.lblTotalDisciplinas.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // gbAcessoRapido
            // 
            this.gbAcessoRapido.Controls.Add(this.flpAcessoRapido);
            this.gbAcessoRapido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbAcessoRapido.Name = "gbAcessoRapido";
            this.gbAcessoRapido.TabIndex = 1;
            this.gbAcessoRapido.TabStop = false;
            this.gbAcessoRapido.Text = "Acesso rápido";
            // 
            // flpAcessoRapido
            // 
            this.flpAcessoRapido.Controls.Add(this.btnRapidoAluno);
            this.flpAcessoRapido.Controls.Add(this.btnRapidoProfessor);
            this.flpAcessoRapido.Controls.Add(this.btnRapidoDisciplina);
            this.flpAcessoRapido.Controls.Add(this.btnRapidoMatriculas);
            this.flpAcessoRapido.Controls.Add(this.btnRapidoRelatorios);
            this.flpAcessoRapido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpAcessoRapido.Name = "flpAcessoRapido";
            this.flpAcessoRapido.Padding = new System.Windows.Forms.Padding(10);
            this.flpAcessoRapido.TabIndex = 0;
            // 
            // btnRapidoAluno
            // 
            this.btnRapidoAluno.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(245)))), ((int)(((byte)(251)))));
            this.btnRapidoAluno.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRapidoAluno.Margin = new System.Windows.Forms.Padding(6);
            this.btnRapidoAluno.Name = "btnRapidoAluno";
            this.btnRapidoAluno.Size = new System.Drawing.Size(200, 40);
            this.btnRapidoAluno.TabIndex = 0;
            this.btnRapidoAluno.Text = "Novo aluno";
            this.btnRapidoAluno.UseVisualStyleBackColor = false;
            // 
            // btnRapidoProfessor
            // 
            this.btnRapidoProfessor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(245)))), ((int)(((byte)(251)))));
            this.btnRapidoProfessor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRapidoProfessor.Margin = new System.Windows.Forms.Padding(6);
            this.btnRapidoProfessor.Name = "btnRapidoProfessor";
            this.btnRapidoProfessor.Size = new System.Drawing.Size(200, 40);
            this.btnRapidoProfessor.TabIndex = 1;
            this.btnRapidoProfessor.Text = "Novo professor";
            this.btnRapidoProfessor.UseVisualStyleBackColor = false;
            // 
            // btnRapidoDisciplina
            // 
            this.btnRapidoDisciplina.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(245)))), ((int)(((byte)(251)))));
            this.btnRapidoDisciplina.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRapidoDisciplina.Margin = new System.Windows.Forms.Padding(6);
            this.btnRapidoDisciplina.Name = "btnRapidoDisciplina";
            this.btnRapidoDisciplina.Size = new System.Drawing.Size(200, 40);
            this.btnRapidoDisciplina.TabIndex = 2;
            this.btnRapidoDisciplina.Text = "Nova disciplina";
            this.btnRapidoDisciplina.UseVisualStyleBackColor = false;
            // 
            // btnRapidoMatriculas
            // 
            this.btnRapidoMatriculas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(245)))), ((int)(((byte)(251)))));
            this.btnRapidoMatriculas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRapidoMatriculas.Margin = new System.Windows.Forms.Padding(6);
            this.btnRapidoMatriculas.Name = "btnRapidoMatriculas";
            this.btnRapidoMatriculas.Size = new System.Drawing.Size(200, 40);
            this.btnRapidoMatriculas.TabIndex = 3;
            this.btnRapidoMatriculas.Text = "Gerenciar matrículas";
            this.btnRapidoMatriculas.UseVisualStyleBackColor = false;
            // 
            // btnRapidoRelatorios
            // 
            this.btnRapidoRelatorios.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(245)))), ((int)(((byte)(251)))));
            this.btnRapidoRelatorios.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRapidoRelatorios.Margin = new System.Windows.Forms.Padding(6);
            this.btnRapidoRelatorios.Name = "btnRapidoRelatorios";
            this.btnRapidoRelatorios.Size = new System.Drawing.Size(200, 40);
            this.btnRapidoRelatorios.TabIndex = 4;
            this.btnRapidoRelatorios.Text = "Emitir relatório";
            this.btnRapidoRelatorios.UseVisualStyleBackColor = false;
            // 
            // FrmInicio
            // 
            this.Controls.Add(this.tlpPrincipal);
            this.Name = "FrmInicio";
            this.Controls.SetChildIndex(this.tlpPrincipal, 0);
            this.tlpPrincipal.ResumeLayout(false);
            this.gbVisaoGeral.ResumeLayout(false);
            this.tlpCards.ResumeLayout(false);
            this.pnlCardAlunos.ResumeLayout(false);
            this.pnlCardProfessores.ResumeLayout(false);
            this.pnlCardDisciplinas.ResumeLayout(false);
            this.gbAcessoRapido.ResumeLayout(false);
            this.flpAcessoRapido.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpPrincipal;
        private System.Windows.Forms.GroupBox gbVisaoGeral;
        private System.Windows.Forms.TableLayoutPanel tlpCards;
        private System.Windows.Forms.Panel pnlCardAlunos;
        private System.Windows.Forms.Label lblTituloAlunos;
        private System.Windows.Forms.Label lblTotalAlunos;
        private System.Windows.Forms.Panel pnlCardProfessores;
        private System.Windows.Forms.Label lblTituloProfessores;
        private System.Windows.Forms.Label lblTotalProfessores;
        private System.Windows.Forms.Panel pnlCardDisciplinas;
        private System.Windows.Forms.Label lblTituloDisciplinas;
        private System.Windows.Forms.Label lblTotalDisciplinas;
        private System.Windows.Forms.GroupBox gbAcessoRapido;
        private System.Windows.Forms.FlowLayoutPanel flpAcessoRapido;
        private System.Windows.Forms.Button btnRapidoAluno;
        private System.Windows.Forms.Button btnRapidoProfessor;
        private System.Windows.Forms.Button btnRapidoDisciplina;
        private System.Windows.Forms.Button btnRapidoMatriculas;
        private System.Windows.Forms.Button btnRapidoRelatorios;
    }
}