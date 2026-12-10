namespace Progreso.Desktop
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tabPrincipal = new TabControl();
            tabFinanzas = new TabPage();
            ucFinanzas = new UcFinanzas();
            tabProductividad = new TabPage();
            ucProductividad = new UcProductividad();
            tabSalud = new TabPage();
            ucSalud = new UcSalud();
            tabConfiguracion = new TabPage();
            ucConfiguracion = new UcConfiguracion();
            tabPrincipal.SuspendLayout();
            tabFinanzas.SuspendLayout();
            tabProductividad.SuspendLayout();
            tabSalud.SuspendLayout();
            tabConfiguracion.SuspendLayout();
            SuspendLayout();
            // 
            // tabPrincipal
            // 
            tabPrincipal.Controls.Add(tabFinanzas);
            tabPrincipal.Controls.Add(tabProductividad);
            tabPrincipal.Controls.Add(tabSalud);
            tabPrincipal.Controls.Add(tabConfiguracion);
            tabPrincipal.Location = new Point(12, 12);
            tabPrincipal.Name = "tabPrincipal";
            tabPrincipal.SelectedIndex = 0;
            tabPrincipal.Size = new Size(1859, 979);
            tabPrincipal.TabIndex = 0;
            // 
            // tabFinanzas
            // 
            tabFinanzas.Controls.Add(ucFinanzas);
            tabFinanzas.Location = new Point(4, 34);
            tabFinanzas.Name = "tabFinanzas";
            tabFinanzas.Padding = new Padding(3);
            tabFinanzas.Size = new Size(1851, 941);
            tabFinanzas.TabIndex = 0;
            tabFinanzas.Text = "Finanzas";
            tabFinanzas.UseVisualStyleBackColor = true;
            // 
            // ucFinanzas
            // 
            ucFinanzas.Location = new Point(6, 6);
            ucFinanzas.Name = "ucFinanzas";
            ucFinanzas.Size = new Size(1839, 929);
            ucFinanzas.TabIndex = 0;
            // 
            // tabProductividad
            // 
            tabProductividad.Controls.Add(ucProductividad);
            tabProductividad.Location = new Point(4, 34);
            tabProductividad.Name = "tabProductividad";
            tabProductividad.Padding = new Padding(3);
            tabProductividad.Size = new Size(1851, 941);
            tabProductividad.TabIndex = 1;
            tabProductividad.Text = "Productividad";
            tabProductividad.UseVisualStyleBackColor = true;
            // 
            // ucProductividad
            // 
            ucProductividad.Location = new Point(6, 6);
            ucProductividad.Name = "ucProductividad";
            ucProductividad.Size = new Size(1796, 829);
            ucProductividad.TabIndex = 0;
            // 
            // tabSalud
            // 
            tabSalud.Controls.Add(ucSalud);
            tabSalud.Location = new Point(4, 34);
            tabSalud.Name = "tabSalud";
            tabSalud.Padding = new Padding(3);
            tabSalud.Size = new Size(1851, 941);
            tabSalud.TabIndex = 2;
            tabSalud.Text = "Salud";
            tabSalud.UseVisualStyleBackColor = true;
            // 
            // ucSalud
            // 
            ucSalud.BackColor = SystemColors.Control;
            ucSalud.Location = new Point(6, 6);
            ucSalud.Name = "ucSalud";
            ucSalud.Size = new Size(1822, 929);
            ucSalud.TabIndex = 0;
            // 
            // tabConfiguracion
            // 
            tabConfiguracion.Controls.Add(ucConfiguracion);
            tabConfiguracion.Location = new Point(4, 34);
            tabConfiguracion.Name = "tabConfiguracion";
            tabConfiguracion.Padding = new Padding(3);
            tabConfiguracion.Size = new Size(1851, 941);
            tabConfiguracion.TabIndex = 3;
            tabConfiguracion.Text = "Configuracion";
            tabConfiguracion.UseVisualStyleBackColor = true;
            // 
            // ucConfiguracion
            // 
            ucConfiguracion.Location = new Point(6, 6);
            ucConfiguracion.Name = "ucConfiguracion";
            ucConfiguracion.Size = new Size(1284, 631);
            ucConfiguracion.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1883, 997);
            Controls.Add(tabPrincipal);
            Name = "Form1";
            Text = "Form1";
            tabPrincipal.ResumeLayout(false);
            tabFinanzas.ResumeLayout(false);
            tabProductividad.ResumeLayout(false);
            tabSalud.ResumeLayout(false);
            tabConfiguracion.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabPrincipal;
        private TabPage tabFinanzas;
        private TabPage tabProductividad;
        private TabPage tabSalud;
        private TabPage tabConfiguracion;
        private UcProductividad ucProductividad;
        private UcSalud ucSalud;
        private UcConfiguracion ucConfiguracion;
        private UcFinanzas ucFinanzas;
    }
}
