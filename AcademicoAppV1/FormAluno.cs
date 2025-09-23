using ReaLTaiizor.Controls;
using ReaLTaiizor.Forms;

namespace AcademicoAppV1
{
    public partial class FormAluno : MaterialForm
    {
        #region Variaveis
        string alunosFileName = "alunos.txt";
        bool isEditMode = false;
        int indexSelecionado = 0;
        #endregion

        #region Metodos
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

        private void Salvar()
        {
            var line = $"{txtMatricula.Text};" +
                $"{txtDataNascimento.Text};" +
                $"{txtNome.Text};" +
                $"{txtEndereco.Text};" +
                $"{txtBairro.Text};" +
                $"{txtCidade.Text};" +
                $"{cboEstado.Text};" +
                $"{txtSenha.Text};";
            if (!isEditMode)
            {
                using (StreamWriter sw = new StreamWriter(alunosFileName, true))
                {
                    sw.WriteLine(line);
                }
            }
            else
            {
                var fileLines = File.ReadAllLines(alunosFileName).ToList();
                fileLines[indexSelecionado] = line;
                File.WriteAllLines(alunosFileName, fileLines);
            }
        }

        private bool ValidaFormulario()
        {
            var error = "";
            if (string.IsNullOrEmpty(txtMatricula.Text))
            {
                error += "Matrícula deve ser informada!\n";
            }
            if (string.IsNullOrEmpty(txtNome.Text))
            {
                error += "Nome deve ser informado!\n";
            }
            if (string.IsNullOrEmpty(txtDataNascimento.Text))
            {
                error += "Data de Nascimento deve ser informada!\n";
            }
            if (!DateTime.TryParse(txtDataNascimento.Text, out _))
            {
                error += "Data de Nascimento inválida!\n";
            }
            if (string.IsNullOrEmpty(txtEndereco.Text))
            {
                error += "Endereço deve ser informado!\n";
            }
            if (string.IsNullOrEmpty(txtBairro.Text))
            {
                error += "Bairro deve ser informado!\n";
            }
            if (string.IsNullOrEmpty(txtCidade.Text))
            {
                error += "Cidade deve ser informada!\n";
            }
            if (string.IsNullOrEmpty(txtSenha.Text))
            {
                error += "Senha deve ser informada!\n";
            }
            if (string.IsNullOrEmpty(cboEstado.Text))
            {
                error += "Estado deve ser informado!\n";
            }
            if (!string.IsNullOrEmpty(error))
            {
                MessageBox.Show("Matrícula deve ser informada!", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            else
            {
                return true;
            }
        }
        #endregion

        #region Eventos
        private void btnNovo_Click(object sender, EventArgs e)
        {
            LimparCampos();
            tabControlCadastro.SelectedIndex = 0;
            txtMatricula.Focus();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Informações não slavas serão perdidas!\n" +
                "Deseja realmente cancelar?", "Atenção",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                LimparCampos();
                tabControlCadastro.SelectedIndex = 1;
            }
        }
        private void btnSalvar_Click(object sender, EventArgs e)
        {
            if(ValidaFormulario())
            {
                Salvar();
                tabControlCadastro.SelectedIndex = 1;
            }
        }
        #endregion
    }
}
