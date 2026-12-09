namespace Progreso.Desktop
{
    partial class FormLogin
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            btnLogin = new Button();
            btnRegistrar = new Button();
            btnVerificarCodigo = new Button();
            txtEmail = new TextBox();
            txtPassword = new TextBox();
            txtCodigo = new TextBox();
            btnSolicitarCodigoRecuperacion = new Button();
            btnRestablecerPassword = new Button();
            label5 = new Label();
            txtNuevaPassword = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15F);
            label1.Location = new Point(36, 9);
            label1.Name = "label1";
            label1.Size = new Size(334, 41);
            label1.TabIndex = 0;
            label1.Text = "Registrarse o Loguearse";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(36, 79);
            label2.Name = "label2";
            label2.Size = new Size(54, 25);
            label2.TabIndex = 1;
            label2.Text = "Email";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(36, 144);
            label3.Name = "label3";
            label3.Size = new Size(87, 25);
            label3.TabIndex = 2;
            label3.Text = "Password";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(36, 207);
            label4.Name = "label4";
            label4.Size = new Size(71, 25);
            label4.TabIndex = 3;
            label4.Text = "Codigo";
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.Lime;
            btnLogin.Font = new Font("Segoe UI", 10F);
            btnLogin.Location = new Point(36, 266);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(145, 49);
            btnLogin.TabIndex = 4;
            btnLogin.Text = "Ingresar";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // btnRegistrar
            // 
            btnRegistrar.BackColor = Color.Blue;
            btnRegistrar.Location = new Point(187, 266);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(227, 49);
            btnRegistrar.TabIndex = 5;
            btnRegistrar.Text = "Registrarse";
            btnRegistrar.UseVisualStyleBackColor = false;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // btnVerificarCodigo
            // 
            btnVerificarCodigo.BackColor = Color.FromArgb(128, 128, 255);
            btnVerificarCodigo.Location = new Point(302, 204);
            btnVerificarCodigo.Name = "btnVerificarCodigo";
            btnVerificarCodigo.Size = new Size(112, 34);
            btnVerificarCodigo.TabIndex = 6;
            btnVerificarCodigo.Text = "Verificar";
            btnVerificarCodigo.UseVisualStyleBackColor = false;
            btnVerificarCodigo.Click += btnVerificarCodigo_Click;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(129, 79);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(285, 31);
            txtEmail.TabIndex = 7;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(129, 141);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new Size(285, 31);
            txtPassword.TabIndex = 8;
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(129, 204);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(150, 31);
            txtCodigo.TabIndex = 9;
            // 
            // btnSolicitarCodigoRecuperacion
            // 
            btnSolicitarCodigoRecuperacion.BackColor = Color.FromArgb(128, 128, 255);
            btnSolicitarCodigoRecuperacion.Location = new Point(36, 321);
            btnSolicitarCodigoRecuperacion.Name = "btnSolicitarCodigoRecuperacion";
            btnSolicitarCodigoRecuperacion.Size = new Size(378, 34);
            btnSolicitarCodigoRecuperacion.TabIndex = 10;
            btnSolicitarCodigoRecuperacion.Text = "Solicitar Codigo Recuperacion";
            btnSolicitarCodigoRecuperacion.UseVisualStyleBackColor = false;
            btnSolicitarCodigoRecuperacion.Click += btnSolicitarCodigoRecuperacion_Click;
            // 
            // btnRestablecerPassword
            // 
            btnRestablecerPassword.BackColor = Color.FromArgb(192, 192, 255);
            btnRestablecerPassword.Location = new Point(36, 361);
            btnRestablecerPassword.Name = "btnRestablecerPassword";
            btnRestablecerPassword.Size = new Size(378, 37);
            btnRestablecerPassword.TabIndex = 11;
            btnRestablecerPassword.Text = "Restablecer Password";
            btnRestablecerPassword.UseVisualStyleBackColor = false;
            btnRestablecerPassword.Click += btnRestablecerPassword_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(36, 416);
            label5.Name = "label5";
            label5.Size = new Size(144, 25);
            label5.TabIndex = 12;
            label5.Text = "Nuevo Password";
            // 
            // txtNuevaPassword
            // 
            txtNuevaPassword.Location = new Point(184, 416);
            txtNuevaPassword.Name = "txtNuevaPassword";
            txtNuevaPassword.Size = new Size(230, 31);
            txtNuevaPassword.TabIndex = 13;
            // 
            // FormLogin
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(448, 450);
            Controls.Add(txtNuevaPassword);
            Controls.Add(label5);
            Controls.Add(btnRestablecerPassword);
            Controls.Add(btnSolicitarCodigoRecuperacion);
            Controls.Add(txtCodigo);
            Controls.Add(txtPassword);
            Controls.Add(txtEmail);
            Controls.Add(btnVerificarCodigo);
            Controls.Add(btnRegistrar);
            Controls.Add(btnLogin);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FormLogin";
            Text = "FormLogin";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button btnLogin;
        private Button btnRegistrar;
        private Button btnVerificarCodigo;
        private TextBox txtEmail;
        private TextBox txtPassword;
        private TextBox txtCodigo;
        private Button btnSolicitarCodigoRecuperacion;
        private Button btnRestablecerPassword;
        private Label label5;
        private TextBox txtNuevaPassword;
    }
}