namespace AcademicoAppV1
{
    partial class FormAluno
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

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormAluno));
            tabControlCadastro = new ReaLTaiizor.Controls.MaterialTabControl();
            tabPageCadastro = new TabPage();
            txtSenha = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            btnCancelar = new ReaLTaiizor.Controls.MaterialButton();
            btnSalvar = new ReaLTaiizor.Controls.MaterialButton();
            btnCidade = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            btnBairro = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            btnEndereco = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            btnNome = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            cboEstado = new ReaLTaiizor.Controls.MaterialComboBox();
            txtDataNascimento = new ReaLTaiizor.Controls.MaterialMaskedTextBox();
            btnMatricula = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            tabPageConsulta = new TabPage();
            imageList1 = new ImageList(components);
            materialListView1 = new ReaLTaiizor.Controls.MaterialListView();
            btnExcluir = new ReaLTaiizor.Controls.MaterialButton();
            btnEditar = new ReaLTaiizor.Controls.MaterialButton();
            btnNovo = new ReaLTaiizor.Controls.MaterialButton();
            tabControlCadastro.SuspendLayout();
            tabPageCadastro.SuspendLayout();
            tabPageConsulta.SuspendLayout();
            SuspendLayout();
            // 
            // tabControlCadastro
            // 
            tabControlCadastro.Controls.Add(tabPageCadastro);
            tabControlCadastro.Controls.Add(tabPageConsulta);
            tabControlCadastro.Depth = 0;
            tabControlCadastro.Dock = DockStyle.Fill;
            tabControlCadastro.ImageList = imageList1;
            tabControlCadastro.Location = new Point(3, 64);
            tabControlCadastro.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            tabControlCadastro.Multiline = true;
            tabControlCadastro.Name = "tabControlCadastro";
            tabControlCadastro.SelectedIndex = 0;
            tabControlCadastro.Size = new Size(794, 427);
            tabControlCadastro.TabIndex = 0;
            // 
            // tabPageCadastro
            // 
            tabPageCadastro.Controls.Add(txtSenha);
            tabPageCadastro.Controls.Add(btnCancelar);
            tabPageCadastro.Controls.Add(btnSalvar);
            tabPageCadastro.Controls.Add(btnCidade);
            tabPageCadastro.Controls.Add(btnBairro);
            tabPageCadastro.Controls.Add(btnEndereco);
            tabPageCadastro.Controls.Add(btnNome);
            tabPageCadastro.Controls.Add(cboEstado);
            tabPageCadastro.Controls.Add(txtDataNascimento);
            tabPageCadastro.Controls.Add(btnMatricula);
            tabPageCadastro.ImageKey = "form.png";
            tabPageCadastro.Location = new Point(4, 31);
            tabPageCadastro.Name = "tabPageCadastro";
            tabPageCadastro.Padding = new Padding(3);
            tabPageCadastro.Size = new Size(786, 392);
            tabPageCadastro.TabIndex = 0;
            tabPageCadastro.Text = "Cadastro";
            tabPageCadastro.UseVisualStyleBackColor = true;
            // 
            // txtSenha
            // 
            txtSenha.AnimateReadOnly = false;
            txtSenha.AutoCompleteMode = AutoCompleteMode.None;
            txtSenha.AutoCompleteSource = AutoCompleteSource.None;
            txtSenha.BackgroundImageLayout = ImageLayout.None;
            txtSenha.CharacterCasing = CharacterCasing.Normal;
            txtSenha.Depth = 0;
            txtSenha.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtSenha.HideSelection = true;
            txtSenha.Hint = "Senha";
            txtSenha.LeadingIcon = Properties.Resources.baseline_fingerprint_black_24dp;
            txtSenha.Location = new Point(17, 287);
            txtSenha.MaxLength = 32767;
            txtSenha.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtSenha.Name = "txtSenha";
            txtSenha.PasswordChar = '●';
            txtSenha.PrefixSuffixText = null;
            txtSenha.ReadOnly = false;
            txtSenha.RightToLeft = RightToLeft.No;
            txtSenha.SelectedText = "";
            txtSenha.SelectionLength = 0;
            txtSenha.SelectionStart = 0;
            txtSenha.ShortcutsEnabled = true;
            txtSenha.Size = new Size(753, 48);
            txtSenha.TabIndex = 20;
            txtSenha.TabStop = false;
            txtSenha.TextAlign = HorizontalAlignment.Left;
            txtSenha.TrailingIcon = null;
            txtSenha.UseSystemPasswordChar = true;
            // 
            // btnCancelar
            // 
            btnCancelar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnCancelar.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnCancelar.Depth = 0;
            btnCancelar.HighEmphasis = true;
            btnCancelar.Icon = null;
            btnCancelar.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            btnCancelar.Location = new Point(582, 344);
            btnCancelar.Margin = new Padding(4, 6, 4, 6);
            btnCancelar.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            btnCancelar.Name = "btnCancelar";
            btnCancelar.NoAccentTextColor = Color.Empty;
            btnCancelar.Size = new Size(96, 36);
            btnCancelar.TabIndex = 19;
            btnCancelar.Text = "CANCELAR";
            btnCancelar.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            btnCancelar.UseAccentColor = false;
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // btnSalvar
            // 
            btnSalvar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnSalvar.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnSalvar.Depth = 0;
            btnSalvar.HighEmphasis = true;
            btnSalvar.Icon = null;
            btnSalvar.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            btnSalvar.Location = new Point(694, 344);
            btnSalvar.Margin = new Padding(4, 6, 4, 6);
            btnSalvar.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            btnSalvar.Name = "btnSalvar";
            btnSalvar.NoAccentTextColor = Color.Empty;
            btnSalvar.Size = new Size(76, 36);
            btnSalvar.TabIndex = 18;
            btnSalvar.Text = "SALVAR";
            btnSalvar.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            btnSalvar.UseAccentColor = false;
            btnSalvar.UseVisualStyleBackColor = true;
            // 
            // btnCidade
            // 
            btnCidade.AnimateReadOnly = false;
            btnCidade.AutoCompleteMode = AutoCompleteMode.None;
            btnCidade.AutoCompleteSource = AutoCompleteSource.None;
            btnCidade.BackgroundImageLayout = ImageLayout.None;
            btnCidade.CharacterCasing = CharacterCasing.Normal;
            btnCidade.Depth = 0;
            btnCidade.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            btnCidade.HideSelection = true;
            btnCidade.Hint = "Cidade";
            btnCidade.LeadingIcon = null;
            btnCidade.Location = new Point(17, 229);
            btnCidade.MaxLength = 32767;
            btnCidade.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            btnCidade.Name = "btnCidade";
            btnCidade.PasswordChar = '\0';
            btnCidade.PrefixSuffixText = null;
            btnCidade.ReadOnly = false;
            btnCidade.RightToLeft = RightToLeft.No;
            btnCidade.SelectedText = "";
            btnCidade.SelectionLength = 0;
            btnCidade.SelectionStart = 0;
            btnCidade.ShortcutsEnabled = true;
            btnCidade.Size = new Size(626, 48);
            btnCidade.TabIndex = 17;
            btnCidade.TabStop = false;
            btnCidade.TextAlign = HorizontalAlignment.Left;
            btnCidade.TrailingIcon = null;
            btnCidade.UseSystemPasswordChar = false;
            // 
            // btnBairro
            // 
            btnBairro.AnimateReadOnly = false;
            btnBairro.AutoCompleteMode = AutoCompleteMode.None;
            btnBairro.AutoCompleteSource = AutoCompleteSource.None;
            btnBairro.BackgroundImageLayout = ImageLayout.None;
            btnBairro.CharacterCasing = CharacterCasing.Normal;
            btnBairro.Depth = 0;
            btnBairro.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            btnBairro.HideSelection = true;
            btnBairro.Hint = "Bairro";
            btnBairro.LeadingIcon = null;
            btnBairro.Location = new Point(17, 175);
            btnBairro.MaxLength = 32767;
            btnBairro.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            btnBairro.Name = "btnBairro";
            btnBairro.PasswordChar = '\0';
            btnBairro.PrefixSuffixText = null;
            btnBairro.ReadOnly = false;
            btnBairro.RightToLeft = RightToLeft.No;
            btnBairro.SelectedText = "";
            btnBairro.SelectionLength = 0;
            btnBairro.SelectionStart = 0;
            btnBairro.ShortcutsEnabled = true;
            btnBairro.Size = new Size(753, 48);
            btnBairro.TabIndex = 16;
            btnBairro.TabStop = false;
            btnBairro.TextAlign = HorizontalAlignment.Left;
            btnBairro.TrailingIcon = null;
            btnBairro.UseSystemPasswordChar = false;
            // 
            // btnEndereco
            // 
            btnEndereco.AnimateReadOnly = false;
            btnEndereco.AutoCompleteMode = AutoCompleteMode.None;
            btnEndereco.AutoCompleteSource = AutoCompleteSource.None;
            btnEndereco.BackgroundImageLayout = ImageLayout.None;
            btnEndereco.CharacterCasing = CharacterCasing.Normal;
            btnEndereco.Depth = 0;
            btnEndereco.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            btnEndereco.HideSelection = true;
            btnEndereco.Hint = "Endereço";
            btnEndereco.LeadingIcon = null;
            btnEndereco.Location = new Point(17, 120);
            btnEndereco.MaxLength = 32767;
            btnEndereco.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            btnEndereco.Name = "btnEndereco";
            btnEndereco.PasswordChar = '\0';
            btnEndereco.PrefixSuffixText = null;
            btnEndereco.ReadOnly = false;
            btnEndereco.RightToLeft = RightToLeft.No;
            btnEndereco.SelectedText = "";
            btnEndereco.SelectionLength = 0;
            btnEndereco.SelectionStart = 0;
            btnEndereco.ShortcutsEnabled = true;
            btnEndereco.Size = new Size(753, 48);
            btnEndereco.TabIndex = 15;
            btnEndereco.TabStop = false;
            btnEndereco.TextAlign = HorizontalAlignment.Left;
            btnEndereco.TrailingIcon = null;
            btnEndereco.UseSystemPasswordChar = false;
            // 
            // btnNome
            // 
            btnNome.AnimateReadOnly = false;
            btnNome.AutoCompleteMode = AutoCompleteMode.None;
            btnNome.AutoCompleteSource = AutoCompleteSource.None;
            btnNome.BackgroundImageLayout = ImageLayout.None;
            btnNome.CharacterCasing = CharacterCasing.Normal;
            btnNome.Depth = 0;
            btnNome.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            btnNome.HideSelection = true;
            btnNome.Hint = "Nome";
            btnNome.LeadingIcon = null;
            btnNome.Location = new Point(17, 66);
            btnNome.MaxLength = 32767;
            btnNome.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            btnNome.Name = "btnNome";
            btnNome.PasswordChar = '\0';
            btnNome.PrefixSuffixText = null;
            btnNome.ReadOnly = false;
            btnNome.RightToLeft = RightToLeft.No;
            btnNome.SelectedText = "";
            btnNome.SelectionLength = 0;
            btnNome.SelectionStart = 0;
            btnNome.ShortcutsEnabled = true;
            btnNome.Size = new Size(753, 48);
            btnNome.TabIndex = 14;
            btnNome.TabStop = false;
            btnNome.TextAlign = HorizontalAlignment.Left;
            btnNome.TrailingIcon = null;
            btnNome.UseSystemPasswordChar = false;
            // 
            // cboEstado
            // 
            cboEstado.AutoResize = false;
            cboEstado.BackColor = Color.FromArgb(255, 255, 255);
            cboEstado.Depth = 0;
            cboEstado.DrawMode = DrawMode.OwnerDrawVariable;
            cboEstado.DropDownHeight = 174;
            cboEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cboEstado.DropDownWidth = 121;
            cboEstado.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold, GraphicsUnit.Pixel);
            cboEstado.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cboEstado.FormattingEnabled = true;
            cboEstado.IntegralHeight = false;
            cboEstado.ItemHeight = 43;
            cboEstado.Items.AddRange(new object[] { "AC", "AL", "AP", "AM", "BA", "CE", "DF", "ES", "GO", "MA", "MS", "MT", "MG", "PA", "PB", "PR", "PE", "PI", "RJ", "RN", "RS", "RO", "RR", "SC", "SP", "SE", "TO" });
            cboEstado.Location = new Point(649, 228);
            cboEstado.MaxDropDownItems = 4;
            cboEstado.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            cboEstado.Name = "cboEstado";
            cboEstado.Size = new Size(121, 49);
            cboEstado.StartIndex = 0;
            cboEstado.TabIndex = 13;
            // 
            // txtDataNascimento
            // 
            txtDataNascimento.AllowPromptAsInput = true;
            txtDataNascimento.AnimateReadOnly = false;
            txtDataNascimento.AsciiOnly = false;
            txtDataNascimento.BackgroundImageLayout = ImageLayout.None;
            txtDataNascimento.BeepOnError = false;
            txtDataNascimento.CutCopyMaskFormat = MaskFormat.IncludeLiterals;
            txtDataNascimento.Depth = 0;
            txtDataNascimento.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtDataNascimento.HidePromptOnLeave = false;
            txtDataNascimento.HideSelection = true;
            txtDataNascimento.Hint = "Data Nascimento";
            txtDataNascimento.InsertKeyMode = InsertKeyMode.Default;
            txtDataNascimento.LeadingIcon = null;
            txtDataNascimento.Location = new Point(520, 12);
            txtDataNascimento.Mask = "00/00/0000";
            txtDataNascimento.MaxLength = 32767;
            txtDataNascimento.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtDataNascimento.Name = "txtDataNascimento";
            txtDataNascimento.PasswordChar = '\0';
            txtDataNascimento.PrefixSuffixText = null;
            txtDataNascimento.PromptChar = '_';
            txtDataNascimento.ReadOnly = false;
            txtDataNascimento.RejectInputOnFirstFailure = false;
            txtDataNascimento.ResetOnPrompt = true;
            txtDataNascimento.ResetOnSpace = true;
            txtDataNascimento.RightToLeft = RightToLeft.No;
            txtDataNascimento.SelectedText = "";
            txtDataNascimento.SelectionLength = 0;
            txtDataNascimento.SelectionStart = 0;
            txtDataNascimento.ShortcutsEnabled = true;
            txtDataNascimento.Size = new Size(250, 48);
            txtDataNascimento.SkipLiterals = true;
            txtDataNascimento.TabIndex = 12;
            txtDataNascimento.TabStop = false;
            txtDataNascimento.Text = "  /  /";
            txtDataNascimento.TextAlign = HorizontalAlignment.Left;
            txtDataNascimento.TextMaskFormat = MaskFormat.IncludeLiterals;
            txtDataNascimento.TrailingIcon = null;
            txtDataNascimento.UseSystemPasswordChar = false;
            txtDataNascimento.ValidatingType = null;
            // 
            // btnMatricula
            // 
            btnMatricula.AnimateReadOnly = false;
            btnMatricula.AutoCompleteMode = AutoCompleteMode.None;
            btnMatricula.AutoCompleteSource = AutoCompleteSource.None;
            btnMatricula.BackgroundImageLayout = ImageLayout.None;
            btnMatricula.CharacterCasing = CharacterCasing.Normal;
            btnMatricula.Depth = 0;
            btnMatricula.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            btnMatricula.HideSelection = true;
            btnMatricula.Hint = "Matrícula";
            btnMatricula.LeadingIcon = null;
            btnMatricula.Location = new Point(17, 12);
            btnMatricula.MaxLength = 32767;
            btnMatricula.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            btnMatricula.Name = "btnMatricula";
            btnMatricula.PasswordChar = '\0';
            btnMatricula.PrefixSuffixText = null;
            btnMatricula.ReadOnly = false;
            btnMatricula.RightToLeft = RightToLeft.No;
            btnMatricula.SelectedText = "";
            btnMatricula.SelectionLength = 0;
            btnMatricula.SelectionStart = 0;
            btnMatricula.ShortcutsEnabled = true;
            btnMatricula.Size = new Size(497, 48);
            btnMatricula.TabIndex = 11;
            btnMatricula.TabStop = false;
            btnMatricula.TextAlign = HorizontalAlignment.Left;
            btnMatricula.TrailingIcon = null;
            btnMatricula.UseSystemPasswordChar = false;
            // 
            // tabPageConsulta
            // 
            tabPageConsulta.Controls.Add(btnNovo);
            tabPageConsulta.Controls.Add(btnEditar);
            tabPageConsulta.Controls.Add(btnExcluir);
            tabPageConsulta.Controls.Add(materialListView1);
            tabPageConsulta.ImageKey = "search.png";
            tabPageConsulta.Location = new Point(4, 31);
            tabPageConsulta.Name = "tabPageConsulta";
            tabPageConsulta.Padding = new Padding(3);
            tabPageConsulta.Size = new Size(786, 392);
            tabPageConsulta.TabIndex = 1;
            tabPageConsulta.Text = "Consulta";
            tabPageConsulta.UseVisualStyleBackColor = true;
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageStream = (ImageListStreamer)resources.GetObject("imageList1.ImageStream");
            imageList1.TransparentColor = Color.Transparent;
            imageList1.Images.SetKeyName(0, "form.png");
            imageList1.Images.SetKeyName(1, "search.png");
            // 
            // materialListView1
            // 
            materialListView1.AutoSizeTable = false;
            materialListView1.BackColor = Color.FromArgb(255, 255, 255);
            materialListView1.BorderStyle = BorderStyle.FixedSingle;
            materialListView1.Depth = 0;
            materialListView1.Dock = DockStyle.Top;
            materialListView1.FullRowSelect = true;
            materialListView1.Location = new Point(3, 3);
            materialListView1.MinimumSize = new Size(200, 100);
            materialListView1.MouseLocation = new Point(-1, -1);
            materialListView1.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            materialListView1.Name = "materialListView1";
            materialListView1.OwnerDraw = true;
            materialListView1.Size = new Size(780, 335);
            materialListView1.TabIndex = 0;
            materialListView1.UseCompatibleStateImageBehavior = false;
            materialListView1.View = View.Details;
            // 
            // btnExcluir
            // 
            btnExcluir.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnExcluir.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnExcluir.Depth = 0;
            btnExcluir.HighEmphasis = true;
            btnExcluir.Icon = null;
            btnExcluir.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            btnExcluir.Location = new Point(699, 347);
            btnExcluir.Margin = new Padding(4, 6, 4, 6);
            btnExcluir.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            btnExcluir.Name = "btnExcluir";
            btnExcluir.NoAccentTextColor = Color.Empty;
            btnExcluir.Size = new Size(80, 36);
            btnExcluir.TabIndex = 1;
            btnExcluir.Text = "EXCLUIR";
            btnExcluir.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            btnExcluir.UseAccentColor = false;
            btnExcluir.UseVisualStyleBackColor = true;
            // 
            // btnEditar
            // 
            btnEditar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnEditar.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnEditar.Depth = 0;
            btnEditar.HighEmphasis = true;
            btnEditar.Icon = null;
            btnEditar.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            btnEditar.Location = new Point(620, 347);
            btnEditar.Margin = new Padding(4, 6, 4, 6);
            btnEditar.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            btnEditar.Name = "btnEditar";
            btnEditar.NoAccentTextColor = Color.Empty;
            btnEditar.Size = new Size(71, 36);
            btnEditar.TabIndex = 2;
            btnEditar.Text = "EDITAR";
            btnEditar.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            btnEditar.UseAccentColor = false;
            btnEditar.UseVisualStyleBackColor = true;
            // 
            // btnNovo
            // 
            btnNovo.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnNovo.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnNovo.Depth = 0;
            btnNovo.HighEmphasis = true;
            btnNovo.Icon = null;
            btnNovo.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            btnNovo.Location = new Point(548, 347);
            btnNovo.Margin = new Padding(4, 6, 4, 6);
            btnNovo.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            btnNovo.Name = "btnNovo";
            btnNovo.NoAccentTextColor = Color.Empty;
            btnNovo.Size = new Size(64, 36);
            btnNovo.TabIndex = 3;
            btnNovo.Text = "NOVO";
            btnNovo.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            btnNovo.UseAccentColor = false;
            btnNovo.UseVisualStyleBackColor = true;
            // 
            // FormAluno
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 494);
            Controls.Add(tabControlCadastro);
            DrawerTabControl = tabControlCadastro;
            MaximizeBox = false;
            Name = "FormAluno";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Cadastro de Alunos";
            tabControlCadastro.ResumeLayout(false);
            tabPageCadastro.ResumeLayout(false);
            tabPageCadastro.PerformLayout();
            tabPageConsulta.ResumeLayout(false);
            tabPageConsulta.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private ReaLTaiizor.Controls.MaterialTabControl tabControlCadastro;
        private TabPage tabPageCadastro;
        private TabPage tabPageConsulta;
        private ImageList imageList1;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtSenha;
        private ReaLTaiizor.Controls.MaterialButton btnCancelar;
        private ReaLTaiizor.Controls.MaterialButton btnSalvar;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit btnCidade;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit btnBairro;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit btnEndereco;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit btnNome;
        private ReaLTaiizor.Controls.MaterialComboBox cboEstado;
        private ReaLTaiizor.Controls.MaterialMaskedTextBox txtDataNascimento;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit btnMatricula;
        private ReaLTaiizor.Controls.MaterialButton btnNovo;
        private ReaLTaiizor.Controls.MaterialButton btnEditar;
        private ReaLTaiizor.Controls.MaterialButton btnExcluir;
        private ReaLTaiizor.Controls.MaterialListView materialListView1;
    }
}