namespace EEZYBOT_ARM_MK2_Proyecto_final___Informatica_2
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
            gBoxConexion = new GroupBox();
            lblTiempoCon = new Label();
            lblBaud = new Label();
            cmbBoxConexion = new ComboBox();
            btnIniciar = new Button();
            gBoxEstado = new GroupBox();
            lblVelocidad = new Label();
            btnVelocidad = new Button();
            lblPinza = new Label();
            lblHombro = new Label();
            lblCodo = new Label();
            lblBase = new Label();
            gBoxTrayectorias = new GroupBox();
            checkBucle = new CheckBox();
            btnAprendizaje = new Button();
            btnCargar = new Button();
            btnExportar = new Button();
            btnReproducir = new Button();
            cmbSecuencias = new ComboBox();
            lblSecuencias = new Label();
            btnGuardarSec = new Button();
            listPasos = new ListBox();
            btnReemplazar = new Button();
            btnEliminar = new Button();
            btnGuardar = new Button();
            lblSQL = new Label();
            gControl = new GroupBox();
            lblEstadoJoy = new Label();
            btnJoy = new Button();
            dgvHistorial = new DataGridView();
            gBoxConexion.SuspendLayout();
            gBoxEstado.SuspendLayout();
            gBoxTrayectorias.SuspendLayout();
            gControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHistorial).BeginInit();
            SuspendLayout();
            // 
            // gBoxConexion
            // 
            gBoxConexion.BackColor = Color.FromArgb(39, 45, 64);
            gBoxConexion.Controls.Add(lblTiempoCon);
            gBoxConexion.Controls.Add(lblBaud);
            gBoxConexion.Controls.Add(cmbBoxConexion);
            gBoxConexion.Controls.Add(btnIniciar);
            gBoxConexion.Font = new Font("MS Reference Sans Serif", 9F);
            gBoxConexion.ForeColor = SystemColors.Control;
            gBoxConexion.Location = new Point(12, 17);
            gBoxConexion.Name = "gBoxConexion";
            gBoxConexion.Size = new Size(268, 214);
            gBoxConexion.TabIndex = 2;
            gBoxConexion.TabStop = false;
            gBoxConexion.Text = "Conexion";
            // 
            // lblTiempoCon
            // 
            lblTiempoCon.AutoSize = true;
            lblTiempoCon.Location = new Point(15, 132);
            lblTiempoCon.Name = "lblTiempoCon";
            lblTiempoCon.Size = new Size(171, 19);
            lblTiempoCon.TabIndex = 7;
            lblTiempoCon.Text = "Tiempo de conexión: ";
            // 
            // lblBaud
            // 
            lblBaud.AutoSize = true;
            lblBaud.Location = new Point(15, 112);
            lblBaud.Name = "lblBaud";
            lblBaud.Size = new Size(83, 19);
            lblBaud.TabIndex = 6;
            lblBaud.Text = "Baudrate:";
            // 
            // cmbBoxConexion
            // 
            cmbBoxConexion.BackColor = Color.FromArgb(25, 25, 40);
            cmbBoxConexion.FlatStyle = FlatStyle.Popup;
            cmbBoxConexion.ForeColor = Color.White;
            cmbBoxConexion.FormattingEnabled = true;
            cmbBoxConexion.Location = new Point(15, 26);
            cmbBoxConexion.Name = "cmbBoxConexion";
            cmbBoxConexion.Size = new Size(151, 27);
            cmbBoxConexion.TabIndex = 5;
            // 
            // btnIniciar
            // 
            btnIniciar.BackColor = Color.SeaGreen;
            btnIniciar.FlatStyle = FlatStyle.Flat;
            btnIniciar.ForeColor = Color.Black;
            btnIniciar.Location = new Point(15, 60);
            btnIniciar.Name = "btnIniciar";
            btnIniciar.Size = new Size(129, 29);
            btnIniciar.TabIndex = 4;
            btnIniciar.Text = "Conectar";
            btnIniciar.UseVisualStyleBackColor = false;
            btnIniciar.Click += btnIniciar_Click;
            // 
            // gBoxEstado
            // 
            gBoxEstado.BackColor = Color.FromArgb(39, 45, 64);
            gBoxEstado.Controls.Add(lblVelocidad);
            gBoxEstado.Controls.Add(btnVelocidad);
            gBoxEstado.Controls.Add(lblPinza);
            gBoxEstado.Controls.Add(lblHombro);
            gBoxEstado.Controls.Add(lblCodo);
            gBoxEstado.Controls.Add(lblBase);
            gBoxEstado.Font = new Font("MS Reference Sans Serif", 9F);
            gBoxEstado.ForeColor = SystemColors.Control;
            gBoxEstado.Location = new Point(297, 17);
            gBoxEstado.Name = "gBoxEstado";
            gBoxEstado.Size = new Size(265, 214);
            gBoxEstado.TabIndex = 3;
            gBoxEstado.TabStop = false;
            gBoxEstado.Text = "Estado";
            // 
            // lblVelocidad
            // 
            lblVelocidad.AutoSize = true;
            lblVelocidad.Location = new Point(15, 176);
            lblVelocidad.Name = "lblVelocidad";
            lblVelocidad.Size = new Size(79, 19);
            lblVelocidad.TabIndex = 5;
            lblVelocidad.Text = "Velocidad";
            // 
            // btnVelocidad
            // 
            btnVelocidad.FlatStyle = FlatStyle.Flat;
            btnVelocidad.ForeColor = Color.White;
            btnVelocidad.Location = new Point(100, 171);
            btnVelocidad.Name = "btnVelocidad";
            btnVelocidad.Size = new Size(94, 29);
            btnVelocidad.TabIndex = 4;
            btnVelocidad.Text = "Medio";
            btnVelocidad.UseVisualStyleBackColor = true;
            btnVelocidad.Click += btnVelocidad_Click;
            // 
            // lblPinza
            // 
            lblPinza.AutoSize = true;
            lblPinza.Location = new Point(15, 133);
            lblPinza.Name = "lblPinza";
            lblPinza.Size = new Size(60, 19);
            lblPinza.TabIndex = 3;
            lblPinza.Text = "Pinza: ";
            // 
            // lblHombro
            // 
            lblHombro.AutoSize = true;
            lblHombro.Location = new Point(14, 69);
            lblHombro.Name = "lblHombro";
            lblHombro.Size = new Size(82, 19);
            lblHombro.TabIndex = 2;
            lblHombro.Text = "Hombro: ";
            // 
            // lblCodo
            // 
            lblCodo.AutoSize = true;
            lblCodo.Location = new Point(14, 101);
            lblCodo.Name = "lblCodo";
            lblCodo.Size = new Size(61, 19);
            lblCodo.TabIndex = 1;
            lblCodo.Text = "Codo: ";
            // 
            // lblBase
            // 
            lblBase.AutoSize = true;
            lblBase.Location = new Point(14, 39);
            lblBase.Name = "lblBase";
            lblBase.Size = new Size(57, 19);
            lblBase.TabIndex = 0;
            lblBase.Text = "Base: ";
            // 
            // gBoxTrayectorias
            // 
            gBoxTrayectorias.BackColor = Color.FromArgb(39, 45, 64);
            gBoxTrayectorias.Controls.Add(checkBucle);
            gBoxTrayectorias.Controls.Add(btnAprendizaje);
            gBoxTrayectorias.Controls.Add(btnCargar);
            gBoxTrayectorias.Controls.Add(btnExportar);
            gBoxTrayectorias.Controls.Add(btnReproducir);
            gBoxTrayectorias.Controls.Add(cmbSecuencias);
            gBoxTrayectorias.Controls.Add(lblSecuencias);
            gBoxTrayectorias.Controls.Add(btnGuardarSec);
            gBoxTrayectorias.Controls.Add(listPasos);
            gBoxTrayectorias.Controls.Add(btnReemplazar);
            gBoxTrayectorias.Controls.Add(btnEliminar);
            gBoxTrayectorias.Controls.Add(btnGuardar);
            gBoxTrayectorias.Font = new Font("MS Reference Sans Serif", 9F);
            gBoxTrayectorias.ForeColor = SystemColors.Control;
            gBoxTrayectorias.Location = new Point(581, 17);
            gBoxTrayectorias.Name = "gBoxTrayectorias";
            gBoxTrayectorias.Size = new Size(503, 440);
            gBoxTrayectorias.TabIndex = 4;
            gBoxTrayectorias.TabStop = false;
            gBoxTrayectorias.Text = "Programación de trayectorias ";
            // 
            // checkBucle
            // 
            checkBucle.AutoSize = true;
            checkBucle.Location = new Point(373, 286);
            checkBucle.Name = "checkBucle";
            checkBucle.Size = new Size(70, 23);
            checkBucle.TabIndex = 13;
            checkBucle.Text = "Bucle";
            checkBucle.UseVisualStyleBackColor = true;
            // 
            // btnAprendizaje
            // 
            btnAprendizaje.BackColor = Color.White;
            btnAprendizaje.FlatStyle = FlatStyle.Flat;
            btnAprendizaje.ForeColor = Color.Black;
            btnAprendizaje.Location = new Point(24, 209);
            btnAprendizaje.Name = "btnAprendizaje";
            btnAprendizaje.Size = new Size(460, 29);
            btnAprendizaje.TabIndex = 12;
            btnAprendizaje.Text = "Modo aprendizaje";
            btnAprendizaje.UseVisualStyleBackColor = false;
            btnAprendizaje.Click += btnAprendizaje_Click;
            // 
            // btnCargar
            // 
            btnCargar.FlatStyle = FlatStyle.Flat;
            btnCargar.ForeColor = Color.White;
            btnCargar.Location = new Point(22, 371);
            btnCargar.Name = "btnCargar";
            btnCargar.Size = new Size(187, 29);
            btnCargar.TabIndex = 11;
            btnCargar.Text = "Cargar desde archivo";
            btnCargar.UseVisualStyleBackColor = true;
            btnCargar.Click += btnCargar_Click;
            // 
            // btnExportar
            // 
            btnExportar.FlatStyle = FlatStyle.Flat;
            btnExportar.ForeColor = Color.White;
            btnExportar.Location = new Point(21, 336);
            btnExportar.Name = "btnExportar";
            btnExportar.Size = new Size(188, 29);
            btnExportar.TabIndex = 10;
            btnExportar.Text = "Exportar a archivo";
            btnExportar.UseVisualStyleBackColor = true;
            btnExportar.Click += btnExportar_Click;
            // 
            // btnReproducir
            // 
            btnReproducir.BackColor = Color.FromArgb(25, 25, 60);
            btnReproducir.FlatStyle = FlatStyle.Flat;
            btnReproducir.ForeColor = Color.White;
            btnReproducir.Location = new Point(186, 283);
            btnReproducir.Name = "btnReproducir";
            btnReproducir.Size = new Size(181, 29);
            btnReproducir.TabIndex = 9;
            btnReproducir.Text = "Reproducir secuencia";
            btnReproducir.UseVisualStyleBackColor = false;
            btnReproducir.Click += btnReproducir_Click;
            // 
            // cmbSecuencias
            // 
            cmbSecuencias.BackColor = Color.FromArgb(25, 25, 40);
            cmbSecuencias.ForeColor = Color.White;
            cmbSecuencias.FormattingEnabled = true;
            cmbSecuencias.Location = new Point(22, 284);
            cmbSecuencias.Name = "cmbSecuencias";
            cmbSecuencias.Size = new Size(151, 27);
            cmbSecuencias.TabIndex = 8;
            // 
            // lblSecuencias
            // 
            lblSecuencias.AutoSize = true;
            lblSecuencias.Location = new Point(21, 257);
            lblSecuencias.Name = "lblSecuencias";
            lblSecuencias.Size = new Size(170, 19);
            lblSecuencias.TabIndex = 7;
            lblSecuencias.Text = "Listado de secuencias";
            // 
            // btnGuardarSec
            // 
            btnGuardarSec.BackColor = Color.FromArgb(25, 25, 60);
            btnGuardarSec.FlatStyle = FlatStyle.Flat;
            btnGuardarSec.ForeColor = Color.White;
            btnGuardarSec.Location = new Point(273, 151);
            btnGuardarSec.Name = "btnGuardarSec";
            btnGuardarSec.Size = new Size(150, 29);
            btnGuardarSec.TabIndex = 6;
            btnGuardarSec.Text = "Guardar secuencia";
            btnGuardarSec.UseVisualStyleBackColor = false;
            btnGuardarSec.Click += btnGuardarSec_Click;
            // 
            // listPasos
            // 
            listPasos.BackColor = Color.FromArgb(25, 25, 40);
            listPasos.Font = new Font("Courier New", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            listPasos.ForeColor = Color.White;
            listPasos.FormattingEnabled = true;
            listPasos.Location = new Point(204, 39);
            listPasos.Name = "listPasos";
            listPasos.Size = new Size(280, 106);
            listPasos.TabIndex = 5;
            // 
            // btnReemplazar
            // 
            btnReemplazar.FlatStyle = FlatStyle.Flat;
            btnReemplazar.ForeColor = Color.White;
            btnReemplazar.Location = new Point(22, 117);
            btnReemplazar.Name = "btnReemplazar";
            btnReemplazar.Size = new Size(169, 29);
            btnReemplazar.TabIndex = 2;
            btnReemplazar.Text = "Reemplazar paso";
            btnReemplazar.UseVisualStyleBackColor = true;
            btnReemplazar.Click += btnReemplazar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.ForeColor = Color.White;
            btnEliminar.Location = new Point(22, 78);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(169, 29);
            btnEliminar.TabIndex = 1;
            btnEliminar.Text = "Eliminar Paso";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(22, 39);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(169, 29);
            btnGuardar.TabIndex = 0;
            btnGuardar.Text = "Guardar posición";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // lblSQL
            // 
            lblSQL.AutoSize = true;
            lblSQL.Font = new Font("Courier New", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSQL.ForeColor = SystemColors.Control;
            lblSQL.Location = new Point(12, 353);
            lblSQL.Name = "lblSQL";
            lblSQL.Size = new Size(170, 17);
            lblSQL.TabIndex = 5;
            lblSQL.Text = "SQL en tiempo real";
            // 
            // gControl
            // 
            gControl.BackColor = Color.FromArgb(39, 45, 64);
            gControl.Controls.Add(lblEstadoJoy);
            gControl.Controls.Add(btnJoy);
            gControl.Font = new Font("MS Reference Sans Serif", 9F);
            gControl.ForeColor = SystemColors.Control;
            gControl.Location = new Point(12, 255);
            gControl.Name = "gControl";
            gControl.Size = new Size(550, 72);
            gControl.TabIndex = 6;
            gControl.TabStop = false;
            gControl.Text = "Control";
            // 
            // lblEstadoJoy
            // 
            lblEstadoJoy.AutoSize = true;
            lblEstadoJoy.Location = new Point(153, 30);
            lblEstadoJoy.Name = "lblEstadoJoy";
            lblEstadoJoy.Size = new Size(228, 19);
            lblEstadoJoy.TabIndex = 7;
            lblEstadoJoy.Text = "Estado: esperando joystick...";
            // 
            // btnJoy
            // 
            btnJoy.FlatStyle = FlatStyle.Flat;
            btnJoy.ForeColor = Color.White;
            btnJoy.Location = new Point(15, 26);
            btnJoy.Name = "btnJoy";
            btnJoy.Size = new Size(129, 29);
            btnJoy.TabIndex = 7;
            btnJoy.Text = "Activar joystick";
            btnJoy.UseVisualStyleBackColor = true;
            btnJoy.Click += btnJoy_Click;
            // 
            // dgvHistorial
            // 
            dgvHistorial.AllowUserToAddRows = false;
            dgvHistorial.AllowUserToDeleteRows = false;
            dgvHistorial.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHistorial.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHistorial.Location = new Point(12, 388);
            dgvHistorial.Name = "dgvHistorial";
            dgvHistorial.ReadOnly = true;
            dgvHistorial.RowHeadersVisible = false;
            dgvHistorial.RowHeadersWidth = 51;
            dgvHistorial.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHistorial.Size = new Size(550, 245);
            dgvHistorial.TabIndex = 7;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(25, 25, 40);
            ClientSize = new Size(1103, 657);
            Controls.Add(dgvHistorial);
            Controls.Add(gControl);
            Controls.Add(lblSQL);
            Controls.Add(gBoxTrayectorias);
            Controls.Add(gBoxConexion);
            Controls.Add(gBoxEstado);
            Name = "Form1";
            Text = "Sistema de Control Articulado 3-DOF";
            gBoxConexion.ResumeLayout(false);
            gBoxConexion.PerformLayout();
            gBoxEstado.ResumeLayout(false);
            gBoxEstado.PerformLayout();
            gBoxTrayectorias.ResumeLayout(false);
            gBoxTrayectorias.PerformLayout();
            gControl.ResumeLayout(false);
            gControl.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHistorial).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private GroupBox gBoxConexion;
        private GroupBox gBoxEstado;
        private Label lblHombro;
        private Label lblCodo;
        private Label lblBase;
        private Label lblPinza;
        private Label lblTiempoCon;
        private Label lblBaud;
        private ComboBox cmbBoxConexion;
        private Button btnIniciar;
        private GroupBox gBoxTrayectorias;
        private ListBox listPasos;
        private Button btnReemplazar;
        private Button btnEliminar;
        private Button btnGuardar;
        private Label lblSQL;
        private Button btnGuardarSec;
        private ComboBox cmbSecuencias;
        private Label lblSecuencias;
        private Button btnReproducir;
        private Button btnExportar;
        private Button btnCargar;
        private GroupBox gControl;
        private Button btnJoy;
        private Label lblEstadoJoy;
        private Button btnAprendizaje;
        private CheckBox checkBucle;
        private Label lblVelocidad;
        private Button btnVelocidad;
        private DataGridView dgvHistorial;
    }
}
