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
            if (string.IsNullOrEmpty(txtDataNascimento.Text))
            {
                error += "Data de Nascimento deve ser informada!\n";
            }
            if (string.IsNullOrEmpty(txtNome.Text))
            {
                error += "Nome deve ser informado!\n";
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

        private void CarregaListView()
        {
            Cursor.Current = Cursors.WaitCursor;
            listViewConsulta.Columns.Clear();
            listViewConsulta.Items.Clear();
            listViewConsulta.Columns.Add("Matricula");
            listViewConsulta.Columns.Add("Data Nascimento");
            listViewConsulta.Columns.Add("Nome");
            listViewConsulta.Columns.Add("Endereço");
            listViewConsulta.Columns.Add("Bairro");
            listViewConsulta.Columns.Add("Cidade");
            listViewConsulta.Columns.Add("Estado");
            listViewConsulta.Columns.Add("Senha");
            var fileLines = File.ReadAllLines(alunosFileName);
            listViewConsulta.AutoResizeColumns(ColumnHeaderAutoResizeStyle.HeaderSize);

            foreach (var line in fileLines)
            {
                var campos = line.Split(';');
                listViewConsulta.Items.Add(new ListViewItem(campos));
            }
            Cursor.Current = Cursors.Default;
        }

        private void Editar()
        {
            if (listViewConsulta.SelectedIndices.Count > 0)
            {
                isEditMode = true;
                indexSelecionado = listViewConsulta.SelectedIndices[0];
                var item = listViewConsulta.SelectedItems[0];
                txtMatricula.Text = item.SubItems[0].Text;
                txtDataNascimento.Text = item.SubItems[1].Text;
                txtNome.Text = item.SubItems[2].Text;
                txtEndereco.Text = item.SubItems[3].Text;
                txtBairro.Text = item.SubItems[4].Text;
                txtCidade.Text = item.SubItems[5].Text;
                cboEstado.Text = item.SubItems[6].Text;
                txtSenha.Text = item.SubItems[7].Text;
                tabControlCadastro.SelectedIndex = 0;
                txtMatricula.Focus();
            }
            else
            {
                MessageBox.Show("Selecione um registro para editar!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void Excluir()
        {
            if (listViewConsulta.SelectedIndices.Count > 0)
            {
                var indexSelecionado = listViewConsulta.SelectedIndices[0];
                if (MessageBox.Show("Deseja realmente excluir o registro selecionado?", "Atenção",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    var fileLines = File.ReadAllLines(alunosFileName).ToList();
                    fileLines.RemoveAt(indexSelecionado);
                    File.WriteAllLines(alunosFileName, fileLines);
                    CarregaListView();
                }
            }
            else
            {
                MessageBox.Show("Selecione um registro para excluir!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
            if (ValidaFormulario())
            {
                Salvar();
                tabControlCadastro.SelectedIndex = 1;
            }
        }
        private void tabPageConsulta_Enter(object sender, EventArgs e)
        {
            CarregaListView();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            Editar();
        }
        private void listViewConsulta_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            Editar();
        }
        private void btnExcluir_Click(object sender, EventArgs e)
        {
            Excluir();
        }
        #endregion
    }
}
