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
            txtNombreBilletera = new TextBox();
            label2 = new Label();
            numTna = new NumericUpDown();
            label3 = new Label();
            btnGuardarBilletera = new Button();
            groupBox1 = new GroupBox();
            dgvBilleteras = new DataGridView();
            btnEliminarBilletera = new Button();
            groupBox2 = new GroupBox();
            btnVerBilletera = new Button();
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
            btnEliminarMeta = new Button();
            dgvMetas = new DataGridView();
            btnCumplirSemanal = new Button();
            btnCrearMeta = new Button();
            label11 = new Label();
            cmbDiaRecordatorio = new ComboBox();
            label10 = new Label();
            numAporteSemanal = new NumericUpDown();
            label9 = new Label();
            numMontoObjetivo = new NumericUpDown();
            label8 = new Label();
            txtNombreMeta = new TextBox();
            ((System.ComponentModel.ISupportInitialize)numTna).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBilleteras).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMovimientos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numMontoMovimiento).BeginInit();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMetas).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numAporteSemanal).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numMontoObjetivo).BeginInit();
            SuspendLayout();
            // 
            // txtNombreBilletera
            // 
            txtNombreBilletera.Location = new Point(197, 39);
            txtNombreBilletera.Name = "txtNombreBilletera";
            txtNombreBilletera.Size = new Size(258, 31);
            txtNombreBilletera.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 39);
            label2.Name = "label2";
            label2.Size = new Size(185, 25);
            label2.TabIndex = 3;
            label2.Text = "nombre de la billetera";
            // 
            // numTna
            // 
            numTna.DecimalPlaces = 2;
            numTna.Location = new Point(197, 83);
            numTna.Maximum = new decimal(new int[] { 1316134911, 2328, 0, 0 });
            numTna.Name = "numTna";
            numTna.Size = new Size(258, 31);
            numTna.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 83);
            label3.Name = "label3";
            label3.Size = new Size(183, 25);
            label3.TabIndex = 5;
            label3.Text = "TNA (%) interes Anual";
            // 
            // btnGuardarBilletera
            // 
            btnGuardarBilletera.BackColor = Color.Lime;
            btnGuardarBilletera.Location = new Point(162, 127);
            btnGuardarBilletera.Name = "btnGuardarBilletera";
            btnGuardarBilletera.Size = new Size(293, 41);
            btnGuardarBilletera.TabIndex = 6;
            btnGuardarBilletera.Text = "Guardar Billetera";
            btnGuardarBilletera.UseVisualStyleBackColor = false;
            btnGuardarBilletera.Click += btnGuardarBilletera_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dgvBilleteras);
            groupBox1.Controls.Add(btnEliminarBilletera);
            groupBox1.Controls.Add(btnGuardarBilletera);
            groupBox1.Controls.Add(txtNombreBilletera);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(numTna);
            groupBox1.Location = new Point(17, 26);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(461, 874);
            groupBox1.TabIndex = 8;
            groupBox1.TabStop = false;
            groupBox1.Text = "Billeteras";
            // 
            // dgvBilleteras
            // 
            dgvBilleteras.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBilleteras.Location = new Point(6, 179);
            dgvBilleteras.Name = "dgvBilleteras";
            dgvBilleteras.RowHeadersWidth = 62;
            dgvBilleteras.Size = new Size(449, 647);
            dgvBilleteras.TabIndex = 9;
            // 
            // btnEliminarBilletera
            // 
            btnEliminarBilletera.BackColor = Color.FromArgb(255, 128, 128);
            btnEliminarBilletera.Location = new Point(6, 130);
            btnEliminarBilletera.Name = "btnEliminarBilletera";
            btnEliminarBilletera.Size = new Size(150, 34);
            btnEliminarBilletera.TabIndex = 8;
            btnEliminarBilletera.Text = "Eliminar Billetera";
            btnEliminarBilletera.UseVisualStyleBackColor = false;
            btnEliminarBilletera.Click += btnEliminarBilletera_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnVerBilletera);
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
            groupBox2.Location = new Point(496, 26);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(597, 874);
            groupBox2.TabIndex = 9;
            groupBox2.TabStop = false;
            groupBox2.Text = "Movimientos";
            // 
            // btnVerBilletera
            // 
            btnVerBilletera.BackColor = Color.FromArgb(128, 128, 255);
            btnVerBilletera.Location = new Point(12, 187);
            btnVerBilletera.Name = "btnVerBilletera";
            btnVerBilletera.Size = new Size(282, 34);
            btnVerBilletera.TabIndex = 10;
            btnVerBilletera.Text = "btnVerBilletera";
            btnVerBilletera.UseVisualStyleBackColor = false;
            // 
            // dgvMovimientos
            // 
            dgvMovimientos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMovimientos.Location = new Point(12, 227);
            dgvMovimientos.Name = "dgvMovimientos";
            dgvMovimientos.RowHeadersWidth = 62;
            dgvMovimientos.Size = new Size(579, 599);
            dgvMovimientos.TabIndex = 9;
            // 
            // btnAgregarMovimiento
            // 
            btnAgregarMovimiento.BackColor = Color.FromArgb(255, 255, 128);
            btnAgregarMovimiento.Location = new Point(300, 190);
            btnAgregarMovimiento.Name = "btnAgregarMovimiento";
            btnAgregarMovimiento.Size = new Size(291, 34);
            btnAgregarMovimiento.TabIndex = 8;
            btnAgregarMovimiento.Text = "Agregar Movimiento";
            btnAgregarMovimiento.UseVisualStyleBackColor = false;
            btnAgregarMovimiento.Click += btnAgregarMovimiento_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(12, 154);
            label7.Name = "label7";
            label7.Size = new Size(183, 25);
            label7.TabIndex = 7;
            label7.Text = "Fecha de Movimiento";
            // 
            // dtpFechaMovimiento
            // 
            dtpFechaMovimiento.Location = new Point(201, 148);
            dtpFechaMovimiento.Name = "dtpFechaMovimiento";
            dtpFechaMovimiento.Size = new Size(390, 31);
            dtpFechaMovimiento.TabIndex = 6;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(12, 117);
            label6.Name = "label6";
            label6.Size = new Size(230, 25);
            label6.TabIndex = 5;
            label6.Text = "Descripcion de Movimiento";
            // 
            // txtDescripcionMovimiento
            // 
            txtDescripcionMovimiento.Location = new Point(242, 111);
            txtDescripcionMovimiento.Name = "txtDescripcionMovimiento";
            txtDescripcionMovimiento.Size = new Size(349, 31);
            txtDescripcionMovimiento.TabIndex = 4;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 79);
            label5.Name = "label5";
            label5.Size = new Size(167, 25);
            label5.TabIndex = 3;
            label5.Text = "Monto Movimiento";
            // 
            // numMontoMovimiento
            // 
            numMontoMovimiento.DecimalPlaces = 2;
            numMontoMovimiento.Location = new Point(185, 77);
            numMontoMovimiento.Maximum = new decimal(new int[] { 1569325055, 23283064, 0, 0 });
            numMontoMovimiento.Name = "numMontoMovimiento";
            numMontoMovimiento.Size = new Size(406, 31);
            numMontoMovimiento.TabIndex = 2;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 42);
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
            cmbTipoMovimiento.Size = new Size(406, 33);
            cmbTipoMovimiento.TabIndex = 0;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(btnEliminarMeta);
            groupBox3.Controls.Add(dgvMetas);
            groupBox3.Controls.Add(btnCumplirSemanal);
            groupBox3.Controls.Add(btnCrearMeta);
            groupBox3.Controls.Add(label11);
            groupBox3.Controls.Add(cmbDiaRecordatorio);
            groupBox3.Controls.Add(label10);
            groupBox3.Controls.Add(numAporteSemanal);
            groupBox3.Controls.Add(label9);
            groupBox3.Controls.Add(numMontoObjetivo);
            groupBox3.Controls.Add(label8);
            groupBox3.Controls.Add(txtNombreMeta);
            groupBox3.Location = new Point(1099, 29);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(599, 874);
            groupBox3.TabIndex = 10;
            groupBox3.TabStop = false;
            groupBox3.Text = "metas";
            // 
            // btnEliminarMeta
            // 
            btnEliminarMeta.Location = new Point(11, 271);
            btnEliminarMeta.Name = "btnEliminarMeta";
            btnEliminarMeta.Size = new Size(139, 34);
            btnEliminarMeta.TabIndex = 11;
            btnEliminarMeta.Text = "Eliminar Meta";
            btnEliminarMeta.UseVisualStyleBackColor = true;
            btnEliminarMeta.Click += btnEliminarMeta_Click;
            // 
            // dgvMetas
            // 
            dgvMetas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMetas.Location = new Point(6, 311);
            dgvMetas.Name = "dgvMetas";
            dgvMetas.RowHeadersWidth = 62;
            dgvMetas.Size = new Size(577, 515);
            dgvMetas.TabIndex = 10;
            // 
            // btnCumplirSemanal
            // 
            btnCumplirSemanal.BackColor = Color.Blue;
            btnCumplirSemanal.Location = new Point(150, 271);
            btnCumplirSemanal.Name = "btnCumplirSemanal";
            btnCumplirSemanal.Size = new Size(332, 34);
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
            // numAporteSemanal
            // 
            numAporteSemanal.DecimalPlaces = 2;
            numAporteSemanal.Location = new Point(178, 141);
            numAporteSemanal.Maximum = new decimal(new int[] { -1304428545, 434162106, 542, 0 });
            numAporteSemanal.Name = "numAporteSemanal";
            numAporteSemanal.Size = new Size(299, 31);
            numAporteSemanal.TabIndex = 4;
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
            // UcFinanzas
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "UcFinanzas";
            Size = new Size(1701, 903);
            ((System.ComponentModel.ISupportInitialize)numTna).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBilleteras).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMovimientos).EndInit();
            ((System.ComponentModel.ISupportInitialize)numMontoMovimiento).EndInit();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMetas).EndInit();
            ((System.ComponentModel.ISupportInitialize)numAporteSemanal).EndInit();
            ((System.ComponentModel.ISupportInitialize)numMontoObjetivo).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private TextBox txtNombreBilletera;
        private Label label2;
        private NumericUpDown numTna;
        private Label label3;
        private Button btnGuardarBilletera;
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
        private NumericUpDown numAporteSemanal;
        private Label label9;
        private NumericUpDown numMontoObjetivo;
        private Button btnEliminarBilletera;
        private Button btnEliminarMeta;
        private DataGridView dgvBilleteras;
        private Button btnVerBilletera;
    }
}
