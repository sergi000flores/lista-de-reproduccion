namespace lista_de_reproduccion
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
            components = new System.ComponentModel.Container();
            btnabrir = new Button();
            btnPlay = new Button();
            btnPause = new Button();
            btnCargar = new Button();
            btnGuardar = new Button();
            btnstop6 = new Button();
            dataGridView1 = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            colurta = new DataGridViewTextBoxColumn();
            Colartista = new DataGridViewTextBoxColumn();
            colalbum = new DataGridViewTextBoxColumn();
            Colgenero = new DataGridViewTextBoxColumn();
            Colduracion = new DataGridViewTextBoxColumn();
            letra = new DataGridViewTextBoxColumn();
            Colportada = new DataGridViewImageColumn();
            lbltiempo = new Label();
            trackBar1 = new TrackBar();
            timer1 = new System.Windows.Forms.Timer(components);
            tracbarvol = new TrackBar();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trackBar1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)tracbarvol).BeginInit();
            SuspendLayout();
            // 
            // btnabrir
            // 
            btnabrir.Location = new Point(37, 353);
            btnabrir.Name = "btnabrir";
            btnabrir.Size = new Size(75, 23);
            btnabrir.TabIndex = 0;
            btnabrir.Text = "Abrir";
            btnabrir.UseVisualStyleBackColor = true;
            btnabrir.Click += btnabrir_Click;
            // 
            // btnPlay
            // 
            btnPlay.Location = new Point(163, 353);
            btnPlay.Name = "btnPlay";
            btnPlay.Size = new Size(75, 23);
            btnPlay.TabIndex = 1;
            btnPlay.Text = "Play";
            btnPlay.UseVisualStyleBackColor = true;
            btnPlay.Click += btnPlay_Click;
            // 
            // btnPause
            // 
            btnPause.Location = new Point(284, 353);
            btnPause.Name = "btnPause";
            btnPause.Size = new Size(75, 23);
            btnPause.TabIndex = 2;
            btnPause.Text = "Pause";
            btnPause.UseVisualStyleBackColor = true;
            btnPause.Click += btnPause_Click;
            // 
            // btnCargar
            // 
            btnCargar.Location = new Point(641, 353);
            btnCargar.Name = "btnCargar";
            btnCargar.Size = new Size(75, 23);
            btnCargar.TabIndex = 3;
            btnCargar.Text = "Cargar lista";
            btnCargar.UseVisualStyleBackColor = true;
            btnCargar.Click += btnCargar_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(521, 353);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(75, 23);
            btnGuardar.TabIndex = 4;
            btnGuardar.Text = "Guardar lista";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnstop6
            // 
            btnstop6.Location = new Point(409, 353);
            btnstop6.Name = "btnstop6";
            btnstop6.Size = new Size(75, 23);
            btnstop6.TabIndex = 5;
            btnstop6.Text = "Stop";
            btnstop6.UseVisualStyleBackColor = true;
            btnstop6.Click += btnstop6_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Column1, colurta, Colartista, colalbum, Colgenero, Colduracion, letra, Colportada });
            dataGridView1.Location = new Point(12, 12);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowTemplate.Height = 60;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(472, 213);
            dataGridView1.TabIndex = 6;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // Column1
            // 
            Column1.HeaderText = "Nombre";
            Column1.Name = "Column1";
            // 
            // colurta
            // 
            colurta.HeaderText = "Ruta";
            colurta.Name = "colurta";
            // 
            // Colartista
            // 
            Colartista.HeaderText = "Artista";
            Colartista.Name = "Colartista";
            // 
            // colalbum
            // 
            colalbum.HeaderText = "Album";
            colalbum.Name = "colalbum";
            // 
            // Colgenero
            // 
            Colgenero.HeaderText = "Genero";
            Colgenero.Name = "Colgenero";
            // 
            // Colduracion
            // 
            Colduracion.HeaderText = "Duracion";
            Colduracion.Name = "Colduracion";
            // 
            // letra
            // 
            letra.HeaderText = "Letra";
            letra.Name = "letra";
            // 
            // Colportada
            // 
            Colportada.HeaderText = "Portada";
            Colportada.ImageLayout = DataGridViewImageCellLayout.Zoom;
            Colportada.Name = "Colportada";
            // 
            // lbltiempo
            // 
            lbltiempo.AutoSize = true;
            lbltiempo.Location = new Point(287, 392);
            lbltiempo.Name = "lbltiempo";
            lbltiempo.Size = new Size(72, 15);
            lbltiempo.TabIndex = 7;
            lbltiempo.Text = "00:00 / 00:00";
            // 
            // trackBar1
            // 
            trackBar1.Location = new Point(163, 382);
            trackBar1.Maximum = 100;
            trackBar1.Name = "trackBar1";
            trackBar1.Size = new Size(104, 45);
            trackBar1.TabIndex = 8;
            trackBar1.Scroll += trackBar1_Scroll;
            // 
            // timer1
            // 
            timer1.Interval = 500;
            timer1.Tick += timer1_Tick;
            // 
            // tracbarvol
            // 
            tracbarvol.Location = new Point(435, 382);
            tracbarvol.Maximum = 100;
            tracbarvol.Name = "tracbarvol";
            tracbarvol.Size = new Size(104, 45);
            tracbarvol.TabIndex = 9;
            tracbarvol.Value = 50;
            tracbarvol.Scroll += tracbarvol_Scroll;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(tracbarvol);
            Controls.Add(trackBar1);
            Controls.Add(lbltiempo);
            Controls.Add(dataGridView1);
            Controls.Add(btnstop6);
            Controls.Add(btnGuardar);
            Controls.Add(btnCargar);
            Controls.Add(btnPause);
            Controls.Add(btnPlay);
            Controls.Add(btnabrir);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)trackBar1).EndInit();
            ((System.ComponentModel.ISupportInitialize)tracbarvol).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnabrir;
        private Button btnPlay;
        private Button btnPause;
        private Button btnCargar;
        private Button btnGuardar;
        private Button btnstop6;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn colurta;
        private DataGridViewTextBoxColumn Colartista;
        private DataGridViewTextBoxColumn colalbum;
        private DataGridViewTextBoxColumn Colgenero;
        private DataGridViewTextBoxColumn Colduracion;
        private DataGridViewTextBoxColumn letra;
        private DataGridViewImageColumn Colportada;
        private Label lbltiempo;
        private TrackBar trackBar1;
        private System.Windows.Forms.Timer timer1;
        private TrackBar tracbarvol;
    }
}
