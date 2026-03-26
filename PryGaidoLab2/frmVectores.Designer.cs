namespace PryGaidoLab2
{
    partial class frmVectores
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

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.grbCargadeDatos = new System.Windows.Forms.GroupBox();
            this.txtNyA = new System.Windows.Forms.TextBox();
            this.lblNyA = new System.Windows.Forms.Label();
            this.btnCargar = new System.Windows.Forms.Button();
            this.grbListadoDeDatos = new System.Windows.Forms.GroupBox();
            this.lstbPersonas = new System.Windows.Forms.ListBox();
            this.btnFor = new System.Windows.Forms.Button();
            this.btnWhile = new System.Windows.Forms.Button();
            this.grbCargadeDatos.SuspendLayout();
            this.grbListadoDeDatos.SuspendLayout();
            this.SuspendLayout();
            // 
            // grbCargadeDatos
            // 
            this.grbCargadeDatos.Controls.Add(this.txtNyA);
            this.grbCargadeDatos.Controls.Add(this.lblNyA);
            this.grbCargadeDatos.Controls.Add(this.btnCargar);
            this.grbCargadeDatos.Location = new System.Drawing.Point(102, 29);
            this.grbCargadeDatos.Name = "grbCargadeDatos";
            this.grbCargadeDatos.Size = new System.Drawing.Size(320, 212);
            this.grbCargadeDatos.TabIndex = 0;
            this.grbCargadeDatos.TabStop = false;
            this.grbCargadeDatos.Text = "Carga de Datos";
            // 
            // txtNyA
            // 
            this.txtNyA.Location = new System.Drawing.Point(166, 55);
            this.txtNyA.Name = "txtNyA";
            this.txtNyA.Size = new System.Drawing.Size(134, 20);
            this.txtNyA.TabIndex = 2;
            // 
            // lblNyA
            // 
            this.lblNyA.AutoSize = true;
            this.lblNyA.Location = new System.Drawing.Point(36, 55);
            this.lblNyA.Name = "lblNyA";
            this.lblNyA.Size = new System.Drawing.Size(92, 13);
            this.lblNyA.TabIndex = 1;
            this.lblNyA.Text = "Nombre y Apellido";
            // 
            // btnCargar
            // 
            this.btnCargar.Location = new System.Drawing.Point(186, 156);
            this.btnCargar.Name = "btnCargar";
            this.btnCargar.Size = new System.Drawing.Size(114, 35);
            this.btnCargar.TabIndex = 0;
            this.btnCargar.Text = "Cargar";
            this.btnCargar.UseVisualStyleBackColor = true;
            this.btnCargar.Click += new System.EventHandler(this.btnCargar_Click);
            // 
            // grbListadoDeDatos
            // 
            this.grbListadoDeDatos.Controls.Add(this.btnWhile);
            this.grbListadoDeDatos.Controls.Add(this.btnFor);
            this.grbListadoDeDatos.Controls.Add(this.lstbPersonas);
            this.grbListadoDeDatos.Location = new System.Drawing.Point(102, 259);
            this.grbListadoDeDatos.Name = "grbListadoDeDatos";
            this.grbListadoDeDatos.Size = new System.Drawing.Size(320, 217);
            this.grbListadoDeDatos.TabIndex = 1;
            this.grbListadoDeDatos.TabStop = false;
            this.grbListadoDeDatos.Text = "Listado de Datos";
            // 
            // lstbPersonas
            // 
            this.lstbPersonas.FormattingEnabled = true;
            this.lstbPersonas.Location = new System.Drawing.Point(39, 19);
            this.lstbPersonas.Name = "lstbPersonas";
            this.lstbPersonas.Size = new System.Drawing.Size(249, 134);
            this.lstbPersonas.TabIndex = 0;
            // 
            // btnFor
            // 
            this.btnFor.Location = new System.Drawing.Point(39, 170);
            this.btnFor.Name = "btnFor";
            this.btnFor.Size = new System.Drawing.Size(89, 23);
            this.btnFor.TabIndex = 1;
            this.btnFor.Text = "Lista con For";
            this.btnFor.UseVisualStyleBackColor = true;
            this.btnFor.Click += new System.EventHandler(this.btnFor_Click);
            // 
            // btnWhile
            // 
            this.btnWhile.Location = new System.Drawing.Point(186, 170);
            this.btnWhile.Name = "btnWhile";
            this.btnWhile.Size = new System.Drawing.Size(102, 23);
            this.btnWhile.TabIndex = 2;
            this.btnWhile.Text = "Lista con While";
            this.btnWhile.UseVisualStyleBackColor = true;
            this.btnWhile.Click += new System.EventHandler(this.btnWhile_Click);
            // 
            // frmVectores
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(639, 488);
            this.Controls.Add(this.grbListadoDeDatos);
            this.Controls.Add(this.grbCargadeDatos);
            this.Name = "frmVectores";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Vectores";
            this.grbCargadeDatos.ResumeLayout(false);
            this.grbCargadeDatos.PerformLayout();
            this.grbListadoDeDatos.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grbCargadeDatos;
        private System.Windows.Forms.TextBox txtNyA;
        private System.Windows.Forms.Label lblNyA;
        private System.Windows.Forms.Button btnCargar;
        private System.Windows.Forms.GroupBox grbListadoDeDatos;
        private System.Windows.Forms.Button btnWhile;
        private System.Windows.Forms.Button btnFor;
        private System.Windows.Forms.ListBox lstbPersonas;
    }
}

