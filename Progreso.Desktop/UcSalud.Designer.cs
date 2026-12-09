namespace Progreso.Desktop
{
    partial class UcSalud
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
            numAlturaCm = new NumericUpDown();
            label2 = new Label();
            numPesoInicial = new NumericUpDown();
            label3 = new Label();
            numPesoObjetivo = new NumericUpDown();
            label4 = new Label();
            btnGuardarPerfilSalud = new Button();
            numPesoActual = new NumericUpDown();
            label5 = new Label();
            btnRegistrarPeso = new Button();
            lblImcResultado = new Label();
            prgPesoInvertido = new ProgressBar();
            dgvPesos = new DataGridView();
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            txtNombreHabito = new TextBox();
            label1 = new Label();
            numMinutosHabito = new NumericUpDown();
            label6 = new Label();
            txtNotasHabito = new TextBox();
            label7 = new Label();
            btnRegistrarTiempo = new Button();
            lblResumenTiempo = new Label();
            pnlGraficoTiempo = new Panel();
            dgvTiempo = new DataGridView();
            groupBox3 = new GroupBox();
            txtTituloLibro = new TextBox();
            label8 = new Label();
            numTotalPaginas = new NumericUpDown();
            label9 = new Label();
            btnCrearLibro = new Button();
            btnSumarTresPaginas = new Button();
            prgLectura = new ProgressBar();
            lblProgresoLectura = new Label();
            dgvLibros = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)numAlturaCm).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numPesoInicial).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numPesoObjetivo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numPesoActual).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvPesos).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numMinutosHabito).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvTiempo).BeginInit();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numTotalPaginas).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvLibros).BeginInit();
            SuspendLayout();
            // 
            // numAlturaCm
            // 
            numAlturaCm.BackColor = Color.Honeydew;
            numAlturaCm.Location = new Point(152, 38);
            numAlturaCm.Maximum = new decimal(new int[] { 300, 0, 0, 0 });
            numAlturaCm.Name = "numAlturaCm";
            numAlturaCm.Size = new Size(215, 31);
            numAlturaCm.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 38);
            label2.Name = "label2";
            label2.Size = new Size(115, 25);
            label2.TabIndex = 2;
            label2.Text = "Altura en Cm";
            // 
            // numPesoInicial
            // 
            numPesoInicial.Location = new Point(152, 77);
            numPesoInicial.Name = "numPesoInicial";
            numPesoInicial.Size = new Size(215, 31);
            numPesoInicial.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 77);
            label3.Name = "label3";
            label3.Size = new Size(98, 25);
            label3.TabIndex = 4;
            label3.Text = "Peso Inicial";
            // 
            // numPesoObjetivo
            // 
            numPesoObjetivo.Location = new Point(152, 118);
            numPesoObjetivo.Name = "numPesoObjetivo";
            numPesoObjetivo.Size = new Size(215, 31);
            numPesoObjetivo.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 120);
            label4.Name = "label4";
            label4.Size = new Size(122, 25);
            label4.TabIndex = 6;
            label4.Text = "Peso Objetivo";
            // 
            // btnGuardarPerfilSalud
            // 
            btnGuardarPerfilSalud.BackColor = Color.FromArgb(128, 255, 128);
            btnGuardarPerfilSalud.Location = new Point(6, 166);
            btnGuardarPerfilSalud.Name = "btnGuardarPerfilSalud";
            btnGuardarPerfilSalud.Size = new Size(361, 43);
            btnGuardarPerfilSalud.TabIndex = 7;
            btnGuardarPerfilSalud.Text = "Guardar Perfil de Salud";
            btnGuardarPerfilSalud.UseVisualStyleBackColor = false;
            btnGuardarPerfilSalud.Click += btnGuardarPerfilSalud_Click;
            // 
            // numPesoActual
            // 
            numPesoActual.Location = new Point(152, 266);
            numPesoActual.Name = "numPesoActual";
            numPesoActual.Size = new Size(215, 31);
            numPesoActual.TabIndex = 8;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(6, 272);
            label5.Name = "label5";
            label5.Size = new Size(103, 25);
            label5.TabIndex = 9;
            label5.Text = "Peso Actual";
            // 
            // btnRegistrarPeso
            // 
            btnRegistrarPeso.BackColor = Color.FromArgb(128, 128, 255);
            btnRegistrarPeso.Location = new Point(6, 304);
            btnRegistrarPeso.Name = "btnRegistrarPeso";
            btnRegistrarPeso.Size = new Size(361, 36);
            btnRegistrarPeso.TabIndex = 10;
            btnRegistrarPeso.Text = "Registrar Peso";
            btnRegistrarPeso.UseVisualStyleBackColor = false;
            btnRegistrarPeso.Click += btnRegistrarPeso_Click;
            // 
            // lblImcResultado
            // 
            lblImcResultado.AutoSize = true;
            lblImcResultado.Location = new Point(6, 223);
            lblImcResultado.Name = "lblImcResultado";
            lblImcResultado.Size = new Size(90, 25);
            lblImcResultado.TabIndex = 11;
            lblImcResultado.Text = "Resultado";
            // 
            // prgPesoInvertido
            // 
            prgPesoInvertido.Location = new Point(6, 346);
            prgPesoInvertido.Name = "prgPesoInvertido";
            prgPesoInvertido.Size = new Size(361, 34);
            prgPesoInvertido.TabIndex = 12;
            // 
            // dgvPesos
            // 
            dgvPesos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPesos.Location = new Point(6, 384);
            dgvPesos.Name = "dgvPesos";
            dgvPesos.RowHeadersWidth = 62;
            dgvPesos.Size = new Size(361, 239);
            dgvPesos.TabIndex = 13;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(dgvPesos);
            groupBox1.Controls.Add(numAlturaCm);
            groupBox1.Controls.Add(prgPesoInvertido);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(btnRegistrarPeso);
            groupBox1.Controls.Add(lblImcResultado);
            groupBox1.Controls.Add(numPesoInicial);
            groupBox1.Controls.Add(numPesoActual);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(numPesoObjetivo);
            groupBox1.Controls.Add(btnGuardarPerfilSalud);
            groupBox1.Location = new Point(14, 14);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(373, 629);
            groupBox1.TabIndex = 14;
            groupBox1.TabStop = false;
            groupBox1.Text = "Peso e IMC";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dgvTiempo);
            groupBox2.Controls.Add(pnlGraficoTiempo);
            groupBox2.Controls.Add(lblResumenTiempo);
            groupBox2.Controls.Add(btnRegistrarTiempo);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(txtNotasHabito);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(numMinutosHabito);
            groupBox2.Controls.Add(label1);
            groupBox2.Controls.Add(txtNombreHabito);
            groupBox2.Location = new Point(393, 14);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(363, 629);
            groupBox2.TabIndex = 15;
            groupBox2.TabStop = false;
            groupBox2.Text = "Hábito de Tiempo";
            // 
            // txtNombreHabito
            // 
            txtNombreHabito.Location = new Point(207, 38);
            txtNombreHabito.Name = "txtNombreHabito";
            txtNombreHabito.Size = new Size(150, 31);
            txtNombreHabito.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(21, 37);
            label1.Name = "label1";
            label1.Size = new Size(166, 25);
            label1.TabIndex = 1;
            label1.Text = "Nombre del Habito";
            // 
            // numMinutosHabito
            // 
            numMinutosHabito.Location = new Point(207, 77);
            numMinutosHabito.Name = "numMinutosHabito";
            numMinutosHabito.Size = new Size(150, 31);
            numMinutosHabito.TabIndex = 2;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(21, 77);
            label6.Name = "label6";
            label6.Size = new Size(165, 25);
            label6.TabIndex = 3;
            label6.Text = "Minutos del Habito";
            // 
            // txtNotasHabito
            // 
            txtNotasHabito.Location = new Point(207, 120);
            txtNotasHabito.Name = "txtNotasHabito";
            txtNotasHabito.Size = new Size(150, 31);
            txtNotasHabito.TabIndex = 4;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(21, 118);
            label7.Name = "label7";
            label7.Size = new Size(147, 25);
            label7.TabIndex = 5;
            label7.Text = "Notas del Habito";
            // 
            // btnRegistrarTiempo
            // 
            btnRegistrarTiempo.BackColor = Color.FromArgb(255, 192, 128);
            btnRegistrarTiempo.Location = new Point(21, 166);
            btnRegistrarTiempo.Name = "btnRegistrarTiempo";
            btnRegistrarTiempo.Size = new Size(336, 43);
            btnRegistrarTiempo.TabIndex = 6;
            btnRegistrarTiempo.Text = "Registrar Tiempo";
            btnRegistrarTiempo.UseVisualStyleBackColor = false;
            btnRegistrarTiempo.Click += btnRegistrarTiempo_Click;
            // 
            // lblResumenTiempo
            // 
            lblResumenTiempo.AutoSize = true;
            lblResumenTiempo.Location = new Point(21, 223);
            lblResumenTiempo.Name = "lblResumenTiempo";
            lblResumenTiempo.Size = new Size(178, 25);
            lblResumenTiempo.TabIndex = 7;
            lblResumenTiempo.Text = "Resumen del Tiempo";
            // 
            // pnlGraficoTiempo
            // 
            pnlGraficoTiempo.Location = new Point(21, 266);
            pnlGraficoTiempo.Name = "pnlGraficoTiempo";
            pnlGraficoTiempo.Size = new Size(336, 150);
            pnlGraficoTiempo.TabIndex = 8;
            // 
            // dgvTiempo
            // 
            dgvTiempo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTiempo.Location = new Point(21, 432);
            dgvTiempo.Name = "dgvTiempo";
            dgvTiempo.RowHeadersWidth = 62;
            dgvTiempo.Size = new Size(336, 191);
            dgvTiempo.TabIndex = 9;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(dgvLibros);
            groupBox3.Controls.Add(lblProgresoLectura);
            groupBox3.Controls.Add(prgLectura);
            groupBox3.Controls.Add(btnSumarTresPaginas);
            groupBox3.Controls.Add(btnCrearLibro);
            groupBox3.Controls.Add(label9);
            groupBox3.Controls.Add(numTotalPaginas);
            groupBox3.Controls.Add(label8);
            groupBox3.Controls.Add(txtTituloLibro);
            groupBox3.Location = new Point(762, 14);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(388, 629);
            groupBox3.TabIndex = 16;
            groupBox3.TabStop = false;
            groupBox3.Text = "Lectura";
            // 
            // txtTituloLibro
            // 
            txtTituloLibro.Location = new Point(142, 38);
            txtTituloLibro.Name = "txtTituloLibro";
            txtTituloLibro.Size = new Size(240, 31);
            txtTituloLibro.TabIndex = 0;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(6, 40);
            label8.Name = "label8";
            label8.Size = new Size(130, 25);
            label8.TabIndex = 1;
            label8.Text = "Titulo del Libro";
            // 
            // numTotalPaginas
            // 
            numTotalPaginas.Location = new Point(221, 83);
            numTotalPaginas.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numTotalPaginas.Name = "numTotalPaginas";
            numTotalPaginas.Size = new Size(161, 31);
            numTotalPaginas.TabIndex = 2;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(6, 83);
            label9.Name = "label9";
            label9.Size = new Size(209, 25);
            label9.TabIndex = 3;
            label9.Text = "Numero Total de Paginas";
            // 
            // btnCrearLibro
            // 
            btnCrearLibro.BackColor = Color.FromArgb(128, 255, 128);
            btnCrearLibro.Font = new Font("Segoe UI", 12F);
            btnCrearLibro.Location = new Point(6, 120);
            btnCrearLibro.Name = "btnCrearLibro";
            btnCrearLibro.Size = new Size(376, 45);
            btnCrearLibro.TabIndex = 4;
            btnCrearLibro.Text = "Crear Libro";
            btnCrearLibro.UseVisualStyleBackColor = false;
            btnCrearLibro.Click += btnCrearLibro_Click;
            // 
            // btnSumarTresPaginas
            // 
            btnSumarTresPaginas.BackColor = Color.Lime;
            btnSumarTresPaginas.Font = new Font("Segoe UI", 12F);
            btnSumarTresPaginas.Location = new Point(6, 171);
            btnSumarTresPaginas.Name = "btnSumarTresPaginas";
            btnSumarTresPaginas.Size = new Size(376, 47);
            btnSumarTresPaginas.TabIndex = 5;
            btnSumarTresPaginas.Text = "Sumar Tres Paginas";
            btnSumarTresPaginas.UseVisualStyleBackColor = false;
            btnSumarTresPaginas.Click += btnSumarTresPaginas_Click;
            // 
            // prgLectura
            // 
            prgLectura.Location = new Point(6, 237);
            prgLectura.Name = "prgLectura";
            prgLectura.Size = new Size(376, 34);
            prgLectura.TabIndex = 6;
            // 
            // lblProgresoLectura
            // 
            lblProgresoLectura.AutoSize = true;
            lblProgresoLectura.Location = new Point(6, 294);
            lblProgresoLectura.Name = "lblProgresoLectura";
            lblProgresoLectura.Size = new Size(145, 25);
            lblProgresoLectura.TabIndex = 7;
            lblProgresoLectura.Text = "Progreso Lectura";
            // 
            // dgvLibros
            // 
            dgvLibros.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLibros.Location = new Point(6, 346);
            dgvLibros.Name = "dgvLibros";
            dgvLibros.RowHeadersWidth = 62;
            dgvLibros.Size = new Size(376, 277);
            dgvLibros.TabIndex = 8;
            // 
            // UcSalud
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "UcSalud";
            Size = new Size(1168, 663);
            ((System.ComponentModel.ISupportInitialize)numAlturaCm).EndInit();
            ((System.ComponentModel.ISupportInitialize)numPesoInicial).EndInit();
            ((System.ComponentModel.ISupportInitialize)numPesoObjetivo).EndInit();
            ((System.ComponentModel.ISupportInitialize)numPesoActual).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvPesos).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numMinutosHabito).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvTiempo).EndInit();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numTotalPaginas).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvLibros).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private NumericUpDown numAlturaCm;
        private Label label2;
        private NumericUpDown numPesoInicial;
        private Label label3;
        private NumericUpDown numPesoObjetivo;
        private Label label4;
        private Button btnGuardarPerfilSalud;
        private NumericUpDown numPesoActual;
        private Label label5;
        private Button btnRegistrarPeso;
        private Label lblImcResultado;
        private ProgressBar prgPesoInvertido;
        private DataGridView dgvPesos;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private Label label1;
        private TextBox txtNombreHabito;
        private Button btnRegistrarTiempo;
        private Label label7;
        private TextBox txtNotasHabito;
        private Label label6;
        private NumericUpDown numMinutosHabito;
        private Label lblResumenTiempo;
        private DataGridView dgvTiempo;
        private Panel pnlGraficoTiempo;
        private GroupBox groupBox3;
        private Label label8;
        private TextBox txtTituloLibro;
        private NumericUpDown numTotalPaginas;
        private Label label9;
        private Button btnSumarTresPaginas;
        private Button btnCrearLibro;
        private Label lblProgresoLectura;
        private ProgressBar prgLectura;
        private DataGridView dgvLibros;
    }
}
