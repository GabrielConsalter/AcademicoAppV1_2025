using ReaLTaiizor.Controls;
using ReaLTaiizor.Forms;

namespace AcademicoAppV1
{
    public partial class FormAluno : MaterialForm
    {
        string alunosFileName = "alunos.txt";
        bool isEditMode = false;
        public FormAluno()
        {
            InitializeComponent();
        }

        private void LimparCampos()
        {
            foreach (var control in tabPageCadastro.Controls)
            {
                if (control is MaterialTextBoxEdit textBox)
                    textBox.Clear();
                if (control is MaterialTextBoxEdit maskedTextBox)
                    maskedTextBox.Clear();
            }
        }

        private void btnNovo_Click(object sender, EventArgs e)
        {
            LimparCampos();
            tabControlCadastro.SelectedIndex = 0;
            txtMatricula.Focus();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Informações não slavas serão perdidas!\n"+
                "Deseja realmente cancelar?","Atenção",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                LimparCampos();
                tabControlCadastro.SelectedIndex = 1;
            }
        }
    }
}
