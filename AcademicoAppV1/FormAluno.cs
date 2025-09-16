using ReaLTaiizor.Controls;
using ReaLTaiizor.Forms;

namespace AcademicoAppV1
{
    public partial class FormAluno: MaterialForm
    {
        string alunosFileName = "alunos.txt";
        bool isEditMode = false;
        public FormAluno()
        {
            InitializeComponent();
        }

        private void LimpaCampo()
        {
            foreach(var control in this.Controls)
            {
                if(control is MaterialTextBoxEdit textBox)
                    textBox.Clear();
                if (control is MaterialTextBoxEdit maskedTextBox)
                    maskedTextBox.Clear();
            }
        }
    }
}
