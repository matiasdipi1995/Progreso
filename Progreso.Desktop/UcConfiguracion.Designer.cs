namespace Progreso.Desktop
{
    partial class UcConfiguracion
    {
        /// <summary> 
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de componentes

        /// <summary> 
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            lblEstadoSync = new Label();
            btnSincronizarAhora = new Button();
            btnCambiarPin = new Button();
            btnReiniciarApp = new Button();
            SuspendLayout();
            // 
            // lblEstadoSync
            // 
            lblEstadoSync.AutoSize = true;
            lblEstadoSync.Location = new Point(27, 33);
            lblEstadoSync.Name = "lblEstadoSync";
            lblEstadoSync.Size = new Size(66, 25);
            lblEstadoSync.TabIndex = 0;
            lblEstadoSync.Text = "Estado";
            // 
            // btnSincronizarAhora
            // 
            btnSincronizarAhora.BackColor = Color.Blue;
            btnSincronizarAhora.Font = new Font("Segoe UI", 12F);
            btnSincronizarAhora.Location = new Point(27, 105);
            btnSincronizarAhora.Name = "btnSincronizarAhora";
            btnSincronizarAhora.Size = new Size(228, 51);
            btnSincronizarAhora.TabIndex = 1;
            btnSincronizarAhora.Text = "Sincronizar ahora";
            btnSincronizarAhora.UseVisualStyleBackColor = false;
            btnSincronizarAhora.Click += btnSincronizarAhora_Click;
            // 
            // btnCambiarPin
            // 
            btnCambiarPin.BackColor = Color.FromArgb(128, 255, 128);
            btnCambiarPin.Location = new Point(27, 162);
            btnCambiarPin.Name = "btnCambiarPin";
            btnCambiarPin.Size = new Size(228, 37);
            btnCambiarPin.TabIndex = 2;
            btnCambiarPin.Text = "Cambiar PIN";
            btnCambiarPin.UseVisualStyleBackColor = false;
            btnCambiarPin.Click += btnCambiarPin_Click;
            // 
            // btnReiniciarApp
            // 
            btnReiniciarApp.BackColor = Color.FromArgb(255, 128, 128);
            btnReiniciarApp.Font = new Font("Segoe UI", 7F);
            btnReiniciarApp.Location = new Point(27, 205);
            btnReiniciarApp.Name = "btnReiniciarApp";
            btnReiniciarApp.Size = new Size(228, 26);
            btnReiniciarApp.TabIndex = 3;
            btnReiniciarApp.Text = "Borrar datos";
            btnReiniciarApp.UseVisualStyleBackColor = false;
            btnReiniciarApp.Click += btnReiniciarApp_Click;
            // 
            // UcConfiguracion
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(btnReiniciarApp);
            Controls.Add(btnCambiarPin);
            Controls.Add(btnSincronizarAhora);
            Controls.Add(lblEstadoSync);
            Name = "UcConfiguracion";
            Size = new Size(283, 277);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblEstadoSync;
        private Button btnSincronizarAhora;
        private Button btnCambiarPin;
        private Button btnReiniciarApp;
    }
}
