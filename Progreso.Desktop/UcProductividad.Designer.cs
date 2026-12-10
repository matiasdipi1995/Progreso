namespace Progreso.Desktop
{
    partial class UcProductividad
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
            groupBox1 = new GroupBox();
            btnMarcarHoyCompletado = new Button();
            dgvHoy = new DataGridView();
            groupBox2 = new GroupBox();
            dgvPasos = new DataGridView();
            btnAgregarPaso = new Button();
            label5 = new Label();
            dtpFechaPaso = new DateTimePicker();
            label4 = new Label();
            numOrdenPaso = new NumericUpDown();
            label3 = new Label();
            txtDescripcionPaso = new TextBox();
            label2 = new Label();
            cmbTareas = new ComboBox();
            btnCrearTarea = new Button();
            label1 = new Label();
            txtTituloTarea = new TextBox();
            groupBox3 = new GroupBox();
            dgvRutinas = new DataGridView();
            btnCrearRutina = new Button();
            clbDiasSemana = new CheckedListBox();
            label6 = new Label();
            txtTituloRutina = new TextBox();
            btnEditarTarea = new Button();
            btnEliminarTarea = new Button();
            btnMarcarPaso = new Button();
            btnEditarPaso = new Button();
            btnEliminarPaso = new Button();
            btnEditarRutina = new Button();
            btnEliminarRutina = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHoy).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPasos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numOrdenPaso).BeginInit();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRutinas).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnMarcarHoyCompletado);
            groupBox1.Controls.Add(dgvHoy);
            groupBox1.Location = new Point(3, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(466, 793);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Resumen Matutino";
            // 
            // btnMarcarHoyCompletado
            // 
            btnMarcarHoyCompletado.BackColor = Color.Lime;
            btnMarcarHoyCompletado.Font = new Font("Segoe UI", 12F);
            btnMarcarHoyCompletado.Location = new Point(6, 704);
            btnMarcarHoyCompletado.Name = "btnMarcarHoyCompletado";
            btnMarcarHoyCompletado.Size = new Size(454, 74);
            btnMarcarHoyCompletado.TabIndex = 1;
            btnMarcarHoyCompletado.Text = "Marcar Hoy Completado";
            btnMarcarHoyCompletado.UseVisualStyleBackColor = false;
            btnMarcarHoyCompletado.Click += btnMarcarHoyCompletado_Click;
            // 
            // dgvHoy
            // 
            dgvHoy.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHoy.Location = new Point(6, 30);
            dgvHoy.Name = "dgvHoy";
            dgvHoy.RowHeadersWidth = 62;
            dgvHoy.Size = new Size(454, 668);
            dgvHoy.TabIndex = 0;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnEliminarPaso);
            groupBox2.Controls.Add(btnEditarPaso);
            groupBox2.Controls.Add(btnMarcarPaso);
            groupBox2.Controls.Add(btnEliminarTarea);
            groupBox2.Controls.Add(btnEditarTarea);
            groupBox2.Controls.Add(dgvPasos);
            groupBox2.Controls.Add(btnAgregarPaso);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(dtpFechaPaso);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(numOrdenPaso);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(txtDescripcionPaso);
            groupBox2.Controls.Add(label2);
            groupBox2.Controls.Add(cmbTareas);
            groupBox2.Controls.Add(btnCrearTarea);
            groupBox2.Controls.Add(label1);
            groupBox2.Controls.Add(txtTituloTarea);
            groupBox2.Location = new Point(475, 12);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(608, 793);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Tareas Temporales por Pasos:";
            // 
            // dgvPasos
            // 
            dgvPasos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPasos.Location = new Point(7, 231);
            dgvPasos.Name = "dgvPasos";
            dgvPasos.RowHeadersWidth = 62;
            dgvPasos.Size = new Size(595, 279);
            dgvPasos.TabIndex = 12;
            // 
            // btnAgregarPaso
            // 
            btnAgregarPaso.BackColor = Color.FromArgb(128, 255, 128);
            btnAgregarPaso.Location = new Point(382, 188);
            btnAgregarPaso.Name = "btnAgregarPaso";
            btnAgregarPaso.Size = new Size(220, 35);
            btnAgregarPaso.TabIndex = 11;
            btnAgregarPaso.Text = "Agregar Paso";
            btnAgregarPaso.UseVisualStyleBackColor = false;
            btnAgregarPaso.Click += btnAgregarPaso_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 200);
            label5.Name = "label5";
            label5.Size = new Size(124, 25);
            label5.TabIndex = 10;
            label5.Text = "Fecha de Paso";
            // 
            // dtpFechaPaso
            // 
            dtpFechaPaso.Location = new Point(147, 194);
            dtpFechaPaso.Name = "dtpFechaPaso";
            dtpFechaPaso.Size = new Size(229, 31);
            dtpFechaPaso.TabIndex = 9;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(377, 157);
            label4.Name = "label4";
            label4.Size = new Size(129, 25);
            label4.TabIndex = 8;
            label4.Text = "Orden de Paso";
            // 
            // numOrdenPaso
            // 
            numOrdenPaso.Location = new Point(512, 155);
            numOrdenPaso.Name = "numOrdenPaso";
            numOrdenPaso.Size = new Size(90, 31);
            numOrdenPaso.TabIndex = 7;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(7, 163);
            label3.Name = "label3";
            label3.Size = new Size(204, 25);
            label3.TabIndex = 6;
            label3.Text = "Descripcion de los  Paso";
            // 
            // txtDescripcionPaso
            // 
            txtDescripcionPaso.Location = new Point(217, 157);
            txtDescripcionPaso.Name = "txtDescripcionPaso";
            txtDescripcionPaso.Size = new Size(154, 31);
            txtDescripcionPaso.TabIndex = 5;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 121);
            label2.Name = "label2";
            label2.Size = new Size(60, 25);
            label2.TabIndex = 4;
            label2.Text = "Tareas";
            // 
            // cmbTareas
            // 
            cmbTareas.FormattingEnabled = true;
            cmbTareas.Location = new Point(72, 118);
            cmbTareas.Name = "cmbTareas";
            cmbTareas.Size = new Size(299, 33);
            cmbTareas.TabIndex = 3;
            // 
            // btnCrearTarea
            // 
            btnCrearTarea.BackColor = Color.FromArgb(192, 255, 192);
            btnCrearTarea.Location = new Point(6, 78);
            btnCrearTarea.Name = "btnCrearTarea";
            btnCrearTarea.Size = new Size(313, 34);
            btnCrearTarea.TabIndex = 2;
            btnCrearTarea.Text = "Crear Tarea";
            btnCrearTarea.UseVisualStyleBackColor = false;
            btnCrearTarea.Click += btnCrearTarea_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 41);
            label1.Name = "label1";
            label1.Size = new Size(101, 25);
            label1.TabIndex = 1;
            label1.Text = "Titulo Tarea";
            // 
            // txtTituloTarea
            // 
            txtTituloTarea.Location = new Point(113, 41);
            txtTituloTarea.Name = "txtTituloTarea";
            txtTituloTarea.Size = new Size(258, 31);
            txtTituloTarea.TabIndex = 0;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(btnEliminarRutina);
            groupBox3.Controls.Add(btnEditarRutina);
            groupBox3.Controls.Add(dgvRutinas);
            groupBox3.Controls.Add(btnCrearRutina);
            groupBox3.Controls.Add(clbDiasSemana);
            groupBox3.Controls.Add(label6);
            groupBox3.Controls.Add(txtTituloRutina);
            groupBox3.Location = new Point(1089, 12);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(603, 793);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "Tareas Temporales por Pasos:";
            // 
            // dgvRutinas
            // 
            dgvRutinas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRutinas.Location = new Point(6, 285);
            dgvRutinas.Name = "dgvRutinas";
            dgvRutinas.RowHeadersWidth = 62;
            dgvRutinas.Size = new Size(591, 377);
            dgvRutinas.TabIndex = 4;
            // 
            // btnCrearRutina
            // 
            btnCrearRutina.BackColor = Color.FromArgb(128, 128, 255);
            btnCrearRutina.Font = new Font("Segoe UI", 12F);
            btnCrearRutina.Location = new Point(6, 140);
            btnCrearRutina.Name = "btnCrearRutina";
            btnCrearRutina.Size = new Size(235, 60);
            btnCrearRutina.TabIndex = 3;
            btnCrearRutina.Text = "Crear Rutina";
            btnCrearRutina.UseVisualStyleBackColor = false;
            btnCrearRutina.Click += btnCrearRutina_Click;
            // 
            // clbDiasSemana
            // 
            clbDiasSemana.FormattingEnabled = true;
            clbDiasSemana.Items.AddRange(new object[] { "Lunes", "Martes", "Miercoles", "Jueves", "Viernes", "Sabado", "Domingo" });
            clbDiasSemana.Location = new Point(247, 72);
            clbDiasSemana.Name = "clbDiasSemana";
            clbDiasSemana.Size = new Size(130, 200);
            clbDiasSemana.TabIndex = 2;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(6, 36);
            label6.Name = "label6";
            label6.Size = new Size(111, 25);
            label6.TabIndex = 1;
            label6.Text = "Titulo Rutina";
            // 
            // txtTituloRutina
            // 
            txtTituloRutina.Location = new Point(123, 35);
            txtTituloRutina.Name = "txtTituloRutina";
            txtTituloRutina.Size = new Size(254, 31);
            txtTituloRutina.TabIndex = 0;
            // 
            // btnEditarTarea
            // 
            btnEditarTarea.Location = new Point(325, 78);
            btnEditarTarea.Name = "btnEditarTarea";
            btnEditarTarea.Size = new Size(112, 34);
            btnEditarTarea.TabIndex = 13;
            btnEditarTarea.Text = "Editar Tarea";
            btnEditarTarea.UseVisualStyleBackColor = true;
            btnEditarTarea.Click += btnEditarTarea_Click;
            // 
            // btnEliminarTarea
            // 
            btnEliminarTarea.Location = new Point(443, 78);
            btnEliminarTarea.Name = "btnEliminarTarea";
            btnEliminarTarea.Size = new Size(159, 34);
            btnEliminarTarea.TabIndex = 14;
            btnEliminarTarea.Text = "Eliminar Tarea";
            btnEliminarTarea.UseVisualStyleBackColor = true;
            btnEliminarTarea.Click += btnEliminarTarea_Click;
            // 
            // btnMarcarPaso
            // 
            btnMarcarPaso.Location = new Point(12, 526);
            btnMarcarPaso.Name = "btnMarcarPaso";
            btnMarcarPaso.Size = new Size(138, 34);
            btnMarcarPaso.TabIndex = 15;
            btnMarcarPaso.Text = "Marcar Hecho";
            btnMarcarPaso.UseVisualStyleBackColor = true;
            btnMarcarPaso.Click += btnMarcarPaso_Click;
            // 
            // btnEditarPaso
            // 
            btnEditarPaso.Location = new Point(156, 526);
            btnEditarPaso.Name = "btnEditarPaso";
            btnEditarPaso.Size = new Size(112, 34);
            btnEditarPaso.TabIndex = 16;
            btnEditarPaso.Text = "Editar Paso";
            btnEditarPaso.UseVisualStyleBackColor = true;
            btnEditarPaso.Click += btnEditarPaso_Click;
            // 
            // btnEliminarPaso
            // 
            btnEliminarPaso.Location = new Point(274, 526);
            btnEliminarPaso.Name = "btnEliminarPaso";
            btnEliminarPaso.Size = new Size(132, 34);
            btnEliminarPaso.TabIndex = 17;
            btnEliminarPaso.Text = "Eliminar Paso";
            btnEliminarPaso.UseVisualStyleBackColor = true;
            btnEliminarPaso.Click += btnEliminarPaso_Click;
            // 
            // btnEditarRutina
            // 
            btnEditarRutina.Location = new Point(19, 668);
            btnEditarRutina.Name = "btnEditarRutina";
            btnEditarRutina.Size = new Size(124, 34);
            btnEditarRutina.TabIndex = 18;
            btnEditarRutina.Text = "Editar Rutina";
            btnEditarRutina.UseVisualStyleBackColor = true;
            btnEditarRutina.Click += btnEditarRutina_Click;
            // 
            // btnEliminarRutina
            // 
            btnEliminarRutina.Location = new Point(158, 668);
            btnEliminarRutina.Name = "btnEliminarRutina";
            btnEliminarRutina.Size = new Size(137, 34);
            btnEliminarRutina.TabIndex = 19;
            btnEliminarRutina.Text = "Eliminar Rutina";
            btnEliminarRutina.UseVisualStyleBackColor = true;
            btnEliminarRutina.Click += btnEliminarRutina_Click;
            // 
            // UcProductividad
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "UcProductividad";
            Size = new Size(1706, 808);
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvHoy).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPasos).EndInit();
            ((System.ComponentModel.ISupportInitialize)numOrdenPaso).EndInit();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRutinas).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private Button btnMarcarHoyCompletado;
        private DataGridView dgvHoy;
        private Button btnCrearTarea;
        private Label label1;
        private TextBox txtTituloTarea;
        private Label label3;
        private TextBox txtDescripcionPaso;
        private Label label2;
        private ComboBox cmbTareas;
        private Label label4;
        private NumericUpDown numOrdenPaso;
        private Label label5;
        private DateTimePicker dtpFechaPaso;
        private DataGridView dgvPasos;
        private Button btnAgregarPaso;
        private Label label6;
        private TextBox txtTituloRutina;
        private CheckedListBox clbDiasSemana;
        private Button btnCrearRutina;
        private DataGridView dgvRutinas;
        private Button btnEliminarTarea;
        private Button btnEditarTarea;
        private Button btnEliminarPaso;
        private Button btnEditarPaso;
        private Button btnMarcarPaso;
        private Button btnEliminarRutina;
        private Button btnEditarRutina;
    }
}
