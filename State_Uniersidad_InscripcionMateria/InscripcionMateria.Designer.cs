namespace State_Uniersidad_InscripcionMateria
{
    partial class InscripcionMateria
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
            this.dtgvInscripciones = new System.Windows.Forms.DataGridView();
            this.lstEstado = new System.Windows.Forms.ListBox();
            this.gbInscripciones = new System.Windows.Forms.GroupBox();
            this.gbEstado = new System.Windows.Forms.GroupBox();
            this.gbMaterias = new System.Windows.Forms.GroupBox();
            this.dtgvMaterias = new System.Windows.Forms.DataGridView();
            this.btnNuevaInscripcion = new System.Windows.Forms.Button();
            this.btnCambiarEstado = new System.Windows.Forms.Button();
            this.cbEstados = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.dtgvInscripciones)).BeginInit();
            this.gbInscripciones.SuspendLayout();
            this.gbEstado.SuspendLayout();
            this.gbMaterias.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgvMaterias)).BeginInit();
            this.SuspendLayout();
            // 
            // dtgvInscripciones
            // 
            this.dtgvInscripciones.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgvInscripciones.Location = new System.Drawing.Point(34, 75);
            this.dtgvInscripciones.MultiSelect = false;
            this.dtgvInscripciones.Name = "dtgvInscripciones";
            this.dtgvInscripciones.RowHeadersWidth = 51;
            this.dtgvInscripciones.RowTemplate.Height = 24;
            this.dtgvInscripciones.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtgvInscripciones.Size = new System.Drawing.Size(480, 252);
            this.dtgvInscripciones.TabIndex = 0;
            this.dtgvInscripciones.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtgvInscripciones_CellContentClick);
            this.dtgvInscripciones.SelectionChanged += new System.EventHandler(this.dtgvInscripciones_SelectionChanged);
            // 
            // lstEstado
            // 
            this.lstEstado.FormattingEnabled = true;
            this.lstEstado.ItemHeight = 16;
            this.lstEstado.Location = new System.Drawing.Point(26, 37);
            this.lstEstado.Name = "lstEstado";
            this.lstEstado.Size = new System.Drawing.Size(332, 68);
            this.lstEstado.TabIndex = 1;
            // 
            // gbInscripciones
            // 
            this.gbInscripciones.Controls.Add(this.cbEstados);
            this.gbInscripciones.Controls.Add(this.btnCambiarEstado);
            this.gbInscripciones.Controls.Add(this.btnNuevaInscripcion);
            this.gbInscripciones.Controls.Add(this.gbMaterias);
            this.gbInscripciones.Controls.Add(this.gbEstado);
            this.gbInscripciones.Controls.Add(this.dtgvInscripciones);
            this.gbInscripciones.Location = new System.Drawing.Point(12, 12);
            this.gbInscripciones.Name = "gbInscripciones";
            this.gbInscripciones.Size = new System.Drawing.Size(1152, 728);
            this.gbInscripciones.TabIndex = 2;
            this.gbInscripciones.TabStop = false;
            this.gbInscripciones.Text = "Inscripciones";
            // 
            // gbEstado
            // 
            this.gbEstado.Controls.Add(this.lstEstado);
            this.gbEstado.Location = new System.Drawing.Point(34, 350);
            this.gbEstado.Name = "gbEstado";
            this.gbEstado.Size = new System.Drawing.Size(396, 139);
            this.gbEstado.TabIndex = 1;
            this.gbEstado.TabStop = false;
            this.gbEstado.Text = "Estado";
            // 
            // gbMaterias
            // 
            this.gbMaterias.Controls.Add(this.dtgvMaterias);
            this.gbMaterias.Location = new System.Drawing.Point(541, 43);
            this.gbMaterias.Name = "gbMaterias";
            this.gbMaterias.Size = new System.Drawing.Size(551, 323);
            this.gbMaterias.TabIndex = 3;
            this.gbMaterias.TabStop = false;
            this.gbMaterias.Text = "Materias";
            // 
            // dtgvMaterias
            // 
            this.dtgvMaterias.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgvMaterias.Location = new System.Drawing.Point(40, 32);
            this.dtgvMaterias.Name = "dtgvMaterias";
            this.dtgvMaterias.RowHeadersWidth = 51;
            this.dtgvMaterias.RowTemplate.Height = 24;
            this.dtgvMaterias.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtgvMaterias.Size = new System.Drawing.Size(480, 252);
            this.dtgvMaterias.TabIndex = 2;
            // 
            // btnNuevaInscripcion
            // 
            this.btnNuevaInscripcion.Location = new System.Drawing.Point(60, 553);
            this.btnNuevaInscripcion.Name = "btnNuevaInscripcion";
            this.btnNuevaInscripcion.Size = new System.Drawing.Size(142, 31);
            this.btnNuevaInscripcion.TabIndex = 4;
            this.btnNuevaInscripcion.Text = "Nueva Inscripcion";
            this.btnNuevaInscripcion.UseVisualStyleBackColor = true;
            this.btnNuevaInscripcion.Click += new System.EventHandler(this.btnNuevaInscripcion_Click);
            // 
            // btnCambiarEstado
            // 
            this.btnCambiarEstado.Location = new System.Drawing.Point(420, 638);
            this.btnCambiarEstado.Name = "btnCambiarEstado";
            this.btnCambiarEstado.Size = new System.Drawing.Size(142, 31);
            this.btnCambiarEstado.TabIndex = 5;
            this.btnCambiarEstado.Text = "Cambiar Estado";
            this.btnCambiarEstado.UseVisualStyleBackColor = true;
            this.btnCambiarEstado.Click += new System.EventHandler(this.btnCambiarEstado_Click);
            // 
            // cbEstados
            // 
            this.cbEstados.FormattingEnabled = true;
            this.cbEstados.Location = new System.Drawing.Point(282, 553);
            this.cbEstados.Name = "cbEstados";
            this.cbEstados.Size = new System.Drawing.Size(280, 24);
            this.cbEstados.TabIndex = 6;
            // 
            // InscripcionMateria
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1187, 761);
            this.Controls.Add(this.gbInscripciones);
            this.Name = "InscripcionMateria";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.InscripcionMateria_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dtgvInscripciones)).EndInit();
            this.gbInscripciones.ResumeLayout(false);
            this.gbEstado.ResumeLayout(false);
            this.gbMaterias.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgvMaterias)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dtgvInscripciones;
        private System.Windows.Forms.ListBox lstEstado;
        private System.Windows.Forms.GroupBox gbInscripciones;
        private System.Windows.Forms.GroupBox gbEstado;
        private System.Windows.Forms.GroupBox gbMaterias;
        private System.Windows.Forms.DataGridView dtgvMaterias;
        private System.Windows.Forms.Button btnCambiarEstado;
        private System.Windows.Forms.Button btnNuevaInscripcion;
        private System.Windows.Forms.ComboBox cbEstados;
    }
}

