namespace Progreso.Desktop
{
    partial class UcFinanzas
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
            cmbBilleteras = new ComboBox();
            label1 = new Label();
            txtNombreBilletera = new TextBox();
            label2 = new Label();
            numTna = new NumericUpDown();
            label3 = new Label();
            btnGuardarBilletera = new Button();
            lblResumenBilletera = new Label();
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            dgvMovimientos = new DataGridView();
            btnAgregarMovimiento = new Button();
            label7 = new Label();
            dtpFechaMovimiento = new DateTimePicker();
            label6 = new Label();
            txtDescripcionMovimiento = new TextBox();
            label5 = new Label();
            numMontoMovimiento = new NumericUpDown();
            label4 = new Label();
            cmbTipoMovimiento = new ComboBox();
            groupBox3 = new GroupBox();
            dgvMetas = new DataGridView();
            btnCumplirSemanal = new Button();
            btnCrearMeta = new Button();
            label11 = new Label();
            cmbDiaRecordatorio = new ComboBox();
            label10 = new Label();
            numAporteSemana = new NumericUpDown();
            label9 = new Label();
            numMontoObjetivo = new NumericUpDown();
            label8 = new Label();
            txtNombreMeta = new TextBox();
            prgMetaSeleccionada = new ProgressBar();
            lblDetalleMeta = new Label();
            ((System.ComponentModel.ISupportInitialize)numTna).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMovimientos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numMontoMovimiento).BeginInit();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMetas).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numAporteSemana).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numMontoObjetivo).BeginInit();
            SuspendLayout();
            // 
            // cmbBilleteras
            // 
            cmbBilleteras.FormattingEnabled = true;
            cmbBilleteras.Location = new Point(85, 36);
            cmbBilleteras.Name = "cmbBilleteras";
            cmbBilleteras.Size = new Size(182, 33);
            cmbBilleteras.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 39);
            label1.Name = "label1";
            label1.Size = new Size(73, 25);
            label1.TabIndex = 1;
            label1.Text = "Billetera";
            // 
            // txtNombreBilletera
            // 
            txtNombreBilletera.Location = new Point(85, 92);
            txtNombreBilletera.Name = "txtNombreBilletera";
            txtNombreBilletera.Size = new Size(182, 31);
            txtNombreBilletera.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 92);
            label2.Name = "label2";
            label2.Size = new Size(75, 25);
            label2.TabIndex = 3;
            label2.Text = "nombre";
            // 
            // numTna
            // 
            numTna.DecimalPlaces = 2;
            numTna.Location = new Point(85, 139);
            numTna.Maximum = new decimal(new int[] { 1316134911, 2328, 0, 0 });
            numTna.Name = "numTna";
            numTna.Size = new Size(182, 31);
            numTna.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 141);
            label3.Name = "label3";
            label3.Size = new Size(66, 25);
            label3.TabIndex = 5;
            label3.Text = "Monto";
            // 
            // btnGuardarBilletera
            // 
            btnGuardarBilletera.BackColor = Color.Blue;
            btnGuardarBilletera.Location = new Point(6, 176);
            btnGuardarBilletera.Name = "btnGuardarBilletera";
            btnGuardarBilletera.Size = new Size(261, 34);
            btnGuardarBilletera.TabIndex = 6;
            btnGuardarBilletera.Text = "Guardar Billetera";
            btnGuardarBilletera.UseVisualStyleBackColor = false;
            btnGuardarBilletera.Click += btnGuardarBilletera_Click;
            // 
            // lblResumenBilletera
            // 
            lblResumenBilletera.AutoSize = true;
            lblResumenBilletera.Location = new Point(6, 240);
            lblResumenBilletera.Name = "lblResumenBilletera";
            lblResumenBilletera.Size = new Size(150, 25);
            lblResumenBilletera.TabIndex = 7;
            lblResumenBilletera.Text = "Resumen Billetera";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(lblResumenBilletera);
            groupBox1.Controls.Add(cmbBilleteras);
            groupBox1.Controls.Add(btnGuardarBilletera);
            groupBox1.Controls.Add(txtNombreBilletera);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(numTna);
            groupBox1.Location = new Point(17, 26);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(300, 288);
            groupBox1.TabIndex = 8;
            groupBox1.TabStop = false;
            groupBox1.Text = "Billeteras";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dgvMovimientos);
            groupBox2.Controls.Add(btnAgregarMovimiento);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(dtpFechaMovimiento);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(txtDescripcionMovimiento);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(numMontoMovimiento);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(cmbTipoMovimiento);
            groupBox2.Location = new Point(352, 26);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(390, 532);
            groupBox2.TabIndex = 9;
            groupBox2.TabStop = false;
            groupBox2.Text = "Movimientos";
            // 
            // dgvMovimientos
            // 
            dgvMovimientos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMovimientos.Location = new Point(12, 256);
            dgvMovimientos.Name = "dgvMovimientos";
            dgvMovimientos.RowHeadersWidth = 62;
            dgvMovimientos.Size = new Size(372, 270);
            dgvMovimientos.TabIndex = 9;
            // 
            // btnAgregarMovimiento
            // 
            btnAgregarMovimiento.BackColor = Color.FromArgb(255, 255, 128);
            btnAgregarMovimiento.Location = new Point(12, 216);
            btnAgregarMovimiento.Name = "btnAgregarMovimiento";
            btnAgregarMovimiento.Size = new Size(372, 34);
            btnAgregarMovimiento.TabIndex = 8;
            btnAgregarMovimiento.Text = "Agregar Movimiento";
            btnAgregarMovimiento.UseVisualStyleBackColor = false;
            btnAgregarMovimiento.Click += btnAgregarMovimiento_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(6, 179);
            label7.Name = "label7";
            label7.Size = new Size(183, 25);
            label7.TabIndex = 7;
            label7.Text = "Fecha de Movimiento";
            // 
            // dtpFechaMovimiento
            // 
            dtpFechaMovimiento.Location = new Point(195, 179);
            dtpFechaMovimiento.Name = "dtpFechaMovimiento";
            dtpFechaMovimiento.Size = new Size(189, 31);
            dtpFechaMovimiento.TabIndex = 6;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(6, 139);
            label6.Name = "label6";
            label6.Size = new Size(230, 25);
            label6.TabIndex = 5;
            label6.Text = "Descripcion de Movimiento";
            // 
            // txtDescripcionMovimiento
            // 
            txtDescripcionMovimiento.Location = new Point(242, 138);
            txtDescripcionMovimiento.Name = "txtDescripcionMovimiento";
            txtDescripcionMovimiento.Size = new Size(142, 31);
            txtDescripcionMovimiento.TabIndex = 4;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(6, 93);
            label5.Name = "label5";
            label5.Size = new Size(167, 25);
            label5.TabIndex = 3;
            label5.Text = "Monto Movimiento";
            // 
            // numMontoMovimiento
            // 
            numMontoMovimiento.DecimalPlaces = 2;
            numMontoMovimiento.Location = new Point(185, 93);
            numMontoMovimiento.Maximum = new decimal(new int[] { 1569325055, 23283064, 0, 0 });
            numMontoMovimiento.Name = "numMontoMovimiento";
            numMontoMovimiento.Size = new Size(199, 31);
            numMontoMovimiento.TabIndex = 2;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 42);
            label4.Name = "label4";
            label4.Size = new Size(173, 25);
            label4.TabIndex = 1;
            label4.Text = "Tipo de Movimiento";
            // 
            // cmbTipoMovimiento
            // 
            cmbTipoMovimiento.FormattingEnabled = true;
            cmbTipoMovimiento.Location = new Point(185, 39);
            cmbTipoMovimiento.Name = "cmbTipoMovimiento";
            cmbTipoMovimiento.Size = new Size(199, 33);
            cmbTipoMovimiento.TabIndex = 0;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(dgvMetas);
            groupBox3.Controls.Add(btnCumplirSemanal);
            groupBox3.Controls.Add(btnCrearMeta);
            groupBox3.Controls.Add(label11);
            groupBox3.Controls.Add(cmbDiaRecordatorio);
            groupBox3.Controls.Add(label10);
            groupBox3.Controls.Add(numAporteSemana);
            groupBox3.Controls.Add(label9);
            groupBox3.Controls.Add(numMontoObjetivo);
            groupBox3.Controls.Add(label8);
            groupBox3.Controls.Add(txtNombreMeta);
            groupBox3.Location = new Point(768, 26);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(495, 526);
            groupBox3.TabIndex = 10;
            groupBox3.TabStop = false;
            groupBox3.Text = "metas";
            // 
            // dgvMetas
            // 
            dgvMetas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMetas.Location = new Point(6, 311);
            dgvMetas.Name = "dgvMetas";
            dgvMetas.RowHeadersWidth = 62;
            dgvMetas.Size = new Size(471, 209);
            dgvMetas.TabIndex = 10;
            // 
            // btnCumplirSemanal
            // 
            btnCumplirSemanal.BackColor = Color.Blue;
            btnCumplirSemanal.Location = new Point(6, 271);
            btnCumplirSemanal.Name = "btnCumplirSemanal";
            btnCumplirSemanal.Size = new Size(471, 34);
            btnCumplirSemanal.TabIndex = 9;
            btnCumplirSemanal.Text = "Cumplir la Semanal";
            btnCumplirSemanal.UseVisualStyleBackColor = false;
            btnCumplirSemanal.Click += btnCumplirSemanal_Click;
            // 
            // btnCrearMeta
            // 
            btnCrearMeta.BackColor = Color.Lime;
            btnCrearMeta.Location = new Point(6, 231);
            btnCrearMeta.Name = "btnCrearMeta";
            btnCrearMeta.Size = new Size(471, 34);
            btnCrearMeta.TabIndex = 8;
            btnCrearMeta.Text = "Crear Meta";
            btnCrearMeta.UseVisualStyleBackColor = false;
            btnCrearMeta.Click += btnCrearMeta_Click;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(6, 189);
            label11.Name = "label11";
            label11.Size = new Size(170, 25);
            label11.TabIndex = 7;
            label11.Text = "Dia de Recordatorio";
            // 
            // cmbDiaRecordatorio
            // 
            cmbDiaRecordatorio.FormattingEnabled = true;
            cmbDiaRecordatorio.Location = new Point(182, 189);
            cmbDiaRecordatorio.Name = "cmbDiaRecordatorio";
            cmbDiaRecordatorio.Size = new Size(295, 33);
            cmbDiaRecordatorio.TabIndex = 6;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(6, 145);
            label10.Name = "label10";
            label10.Size = new Size(168, 25);
            label10.TabIndex = 5;
            label10.Text = "Aporte por Semana";
            // 
            // numAporteSemana
            // 
            numAporteSemana.DecimalPlaces = 2;
            numAporteSemana.Location = new Point(178, 141);
            numAporteSemana.Maximum = new decimal(new int[] { -1304428545, 434162106, 542, 0 });
            numAporteSemana.Name = "numAporteSemana";
            numAporteSemana.Size = new Size(299, 31);
            numAporteSemana.TabIndex = 4;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(6, 95);
            label9.Name = "label9";
            label9.Size = new Size(168, 25);
            label9.TabIndex = 3;
            label9.Text = "Monto del Objetivo";
            // 
            // numMontoObjetivo
            // 
            numMontoObjetivo.DecimalPlaces = 2;
            numMontoObjetivo.Location = new Point(178, 93);
            numMontoObjetivo.Maximum = new decimal(new int[] { 1569325055, 23283064, 0, 0 });
            numMontoObjetivo.Name = "numMontoObjetivo";
            numMontoObjetivo.Size = new Size(299, 31);
            numMontoObjetivo.TabIndex = 2;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(6, 39);
            label8.Name = "label8";
            label8.Size = new Size(166, 25);
            label8.TabIndex = 1;
            label8.Text = "Nombre de la Meta";
            // 
            // txtNombreMeta
            // 
            txtNombreMeta.Location = new Point(178, 42);
            txtNombreMeta.Name = "txtNombreMeta";
            txtNombreMeta.Size = new Size(299, 31);
            txtNombreMeta.TabIndex = 0;
            // 
            // prgMetaSeleccionada
            // 
            prgMetaSeleccionada.Location = new Point(23, 337);
            prgMetaSeleccionada.Name = "prgMetaSeleccionada";
            prgMetaSeleccionada.Size = new Size(294, 209);
            prgMetaSeleccionada.TabIndex = 11;
            // 
            // lblDetalleMeta
            // 
            lblDetalleMeta.AutoSize = true;
            lblDetalleMeta.Location = new Point(29, 573);
            lblDetalleMeta.Name = "lblDetalleMeta";
            lblDetalleMeta.Size = new Size(154, 25);
            lblDetalleMeta.TabIndex = 12;
            lblDetalleMeta.Text = "Detalle de la Meta";
            // 
            // UcFinanzas
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(lblDetalleMeta);
            Controls.Add(prgMetaSeleccionada);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "UcFinanzas";
            Size = new Size(1280, 729);
            ((System.ComponentModel.ISupportInitialize)numTna).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMovimientos).EndInit();
            ((System.ComponentModel.ISupportInitialize)numMontoMovimiento).EndInit();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMetas).EndInit();
            ((System.ComponentModel.ISupportInitialize)numAporteSemana).EndInit();
            ((System.ComponentModel.ISupportInitialize)numMontoObjetivo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbBilleteras;
        private Label label1;
        private TextBox txtNombreBilletera;
        private Label label2;
        private NumericUpDown numTna;
        private Label label3;
        private Button btnGuardarBilletera;
        private Label lblResumenBilletera;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private DateTimePicker dtpFechaMovimiento;
        private Label label6;
        private TextBox txtDescripcionMovimiento;
        private Label label5;
        private NumericUpDown numMontoMovimiento;
        private Label label4;
        private ComboBox cmbTipoMovimiento;
        private DataGridView dgvMovimientos;
        private Button btnAgregarMovimiento;
        private Label label7;
        private GroupBox groupBox3;
        private Label label8;
        private TextBox txtNombreMeta;
        private DataGridView dgvMetas;
        private Button btnCumplirSemanal;
        private Button btnCrearMeta;
        private Label label11;
        private ComboBox cmbDiaRecordatorio;
        private Label label10;
        private NumericUpDown numAporteSemana;
        private Label label9;
        private NumericUpDown numMontoObjetivo;
        private ProgressBar prgMetaSeleccionada;
        private Label lblDetalleMeta;
    }
}
