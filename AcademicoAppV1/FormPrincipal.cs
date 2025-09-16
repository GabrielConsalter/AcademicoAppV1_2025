using ReaLTaiizor.Forms;

namespace AcademicoAppV1
{
    public partial class FormPrincipal : MaterialForm
    {
        public FormPrincipal()
        {
            InitializeComponent();
        }

        private void alunosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormAluno formAluno = new FormAluno();
            // Definindo form principal como pai de form aluno
            formAluno.MdiParent = this;
            // Apresenta formulário aluno
            formAluno.Show();
        }
    }
}
