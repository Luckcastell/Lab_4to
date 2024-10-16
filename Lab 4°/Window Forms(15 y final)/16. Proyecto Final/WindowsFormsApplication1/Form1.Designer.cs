namespace WindowsFormsApplication1
{
    partial class Menu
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
            this.Titulo = new System.Windows.Forms.Label();
            this.boton_jugar = new System.Windows.Forms.Button();
            this.boton_salir = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // Titulo
            // 
            this.Titulo.AutoSize = true;
            this.Titulo.Font = new System.Drawing.Font("Modern No. 20", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Titulo.Location = new System.Drawing.Point(18, 92);
            this.Titulo.Name = "Titulo";
            this.Titulo.Size = new System.Drawing.Size(443, 31);
            this.Titulo.TabIndex = 0;
            this.Titulo.Text = "PRODUCTO PROYECTO FINAL";
            // 
            // boton_jugar
            // 
            this.boton_jugar.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.boton_jugar.Location = new System.Drawing.Point(117, 290);
            this.boton_jugar.Name = "boton_jugar";
            this.boton_jugar.Size = new System.Drawing.Size(238, 66);
            this.boton_jugar.TabIndex = 1;
            this.boton_jugar.Text = "JUGARR";
            this.boton_jugar.UseVisualStyleBackColor = true;
            this.boton_jugar.MouseClick += new System.Windows.Forms.MouseEventHandler(this.boton_jugar_MouseClick);
            // 
            // boton_salir
            // 
            this.boton_salir.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.boton_salir.Location = new System.Drawing.Point(376, 418);
            this.boton_salir.Name = "boton_salir";
            this.boton_salir.Size = new System.Drawing.Size(96, 31);
            this.boton_salir.TabIndex = 2;
            this.boton_salir.Text = "SALIRR";
            this.boton_salir.UseVisualStyleBackColor = true;
            this.boton_salir.UseWaitCursor = true;
            this.boton_salir.MouseClick += new System.Windows.Forms.MouseEventHandler(this.boton_salir_MouseClick);
            // 
            // Menu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(484, 461);
            this.ControlBox = false;
            this.Controls.Add(this.boton_salir);
            this.Controls.Add(this.boton_jugar);
            this.Controls.Add(this.Titulo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Menu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Menu";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label Titulo;
        private System.Windows.Forms.Button boton_jugar;
        private System.Windows.Forms.Button boton_salir;
    }
}

