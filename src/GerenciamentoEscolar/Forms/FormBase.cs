using System;
using System.Drawing;
using System.Windows.Forms;

namespace GerenciamentoEscolar.Forms
{
    public partial class BaseForm : Form
    {
        public BaseForm()
        {
            InitializeComponent();
        }

        protected void DestacarMenuAtivo(Button botaoAtivo)
        {
            botaoAtivo.BackColor = Color.FromArgb(214, 234, 248);
            botaoAtivo.ForeColor = Color.FromArgb(27, 79, 114);
            botaoAtivo.Font = new Font(botaoAtivo.Font, FontStyle.Bold);
        }

        private void MenuButton_Click(object sender, EventArgs e)
        {
            if (!(sender is Button btn)) return;

            Form destino = null;

            if (btn == btnMenuInicio && !(this is FrmInicio))
                destino = new FrmInicio();
            else if (btn == btnMenuAlunos && !(this is FormAlunos))
                destino = new FormAlunos();
            else if (btn == btnMenuProfessores && !(this is FormProfessores))
                destino = new FormProfessores();
            else if (btn == btnMenuDisciplinas && !(this is FormDisciplinas))
                destino = new FormDisciplinas();
            else if (btn == btnMenuMatriculas && !(this is FormMatriculas))
                destino = new FormMatriculas();
            else if (btn == btnMenuRelatorios && !(this is FormRelatorios))
                destino = new FormRelatorios();

            if (destino != null)
            {
                destino.Show();
                this.Hide();
                destino.FormClosed += (s, args) => this.Close();
            }
        }
    }
}