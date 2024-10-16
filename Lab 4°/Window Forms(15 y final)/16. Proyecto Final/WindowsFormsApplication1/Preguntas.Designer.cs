namespace Proyecto_Final
{
    partial class Preguntas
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
            this.Respuesta1 = new System.Windows.Forms.Button();
            this.Pregunta = new System.Windows.Forms.Label();
            this.Respuesta2 = new System.Windows.Forms.Button();
            this.Respuesta3 = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.Salir_boton = new System.Windows.Forms.Button();
            this.Titulo = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // Respuesta1
            // 
            this.Respuesta1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Respuesta1.Location = new System.Drawing.Point(37, 265);
            this.Respuesta1.Name = "Respuesta1";
            this.Respuesta1.Size = new System.Drawing.Size(405, 50);
            this.Respuesta1.TabIndex = 1;
            this.Respuesta1.UseVisualStyleBackColor = true;
            this.Respuesta1.Click += new System.EventHandler(this.boton1_Click);
            this.Respuesta1.MouseMove += new System.Windows.Forms.MouseEventHandler(this.panel1_MouseMove);
            // 
            // Pregunta
            // 
            this.Pregunta.Font = new System.Drawing.Font("Modern No. 20", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Pregunta.Location = new System.Drawing.Point(12, 25);
            this.Pregunta.Name = "Pregunta";
            this.Pregunta.Size = new System.Drawing.Size(460, 96);
            this.Pregunta.TabIndex = 4;
            this.Pregunta.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.Pregunta.MouseMove += new System.Windows.Forms.MouseEventHandler(this.panel1_MouseMove);
            // 
            // Respuesta2
            // 
            this.Respuesta2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Respuesta2.Location = new System.Drawing.Point(37, 334);
            this.Respuesta2.Name = "Respuesta2";
            this.Respuesta2.Size = new System.Drawing.Size(405, 50);
            this.Respuesta2.TabIndex = 5;
            this.Respuesta2.UseVisualStyleBackColor = true;
            this.Respuesta2.Click += new System.EventHandler(this.boton1_Click);
            this.Respuesta2.MouseMove += new System.Windows.Forms.MouseEventHandler(this.panel1_MouseMove);
            // 
            // Respuesta3
            // 
            this.Respuesta3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Respuesta3.Location = new System.Drawing.Point(37, 400);
            this.Respuesta3.Name = "Respuesta3";
            this.Respuesta3.Size = new System.Drawing.Size(405, 50);
            this.Respuesta3.TabIndex = 6;
            this.Respuesta3.UseVisualStyleBackColor = true;
            this.Respuesta3.Click += new System.EventHandler(this.boton1_Click);
            this.Respuesta3.MouseMove += new System.Windows.Forms.MouseEventHandler(this.panel1_MouseMove);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Maroon;
            this.panel1.Controls.Add(this.Salir_boton);
            this.panel1.Controls.Add(this.Titulo);
            this.panel1.Location = new System.Drawing.Point(453, 474);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(503, 500);
            this.panel1.TabIndex = 7;
            this.panel1.MouseMove += new System.Windows.Forms.MouseEventHandler(this.panel1_MouseMove);
            // 
            // Salir_boton
            // 
            this.Salir_boton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Salir_boton.Location = new System.Drawing.Point(179, 436);
            this.Salir_boton.Name = "Salir_boton";
            this.Salir_boton.Size = new System.Drawing.Size(132, 44);
            this.Salir_boton.TabIndex = 2;
            this.Salir_boton.Text = "Okey, Perdon Plate";
            this.Salir_boton.UseVisualStyleBackColor = true;
            this.Salir_boton.Click += new System.EventHandler(this.Salir_boton_Click);
            this.Salir_boton.MouseMove += new System.Windows.Forms.MouseEventHandler(this.panel1_MouseMove);
            // 
            // Titulo
            // 
            this.Titulo.Cursor = System.Windows.Forms.Cursors.Cross;
            this.Titulo.Font = new System.Drawing.Font("Modern No. 20", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Titulo.Location = new System.Drawing.Point(11, 141);
            this.Titulo.Name = "Titulo";
            this.Titulo.Size = new System.Drawing.Size(460, 232);
            this.Titulo.TabIndex = 1;
            this.Titulo.Text = "¡MAL! ASI NO ES COMO YO LO QUERIA";
            this.Titulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.Titulo.MouseMove += new System.Windows.Forms.MouseEventHandler(this.panel1_MouseMove);
            // 
            // Preguntas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Gray;
            this.ClientSize = new System.Drawing.Size(500, 500);
            this.ControlBox = false;
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.Respuesta3);
            this.Controls.Add(this.Respuesta2);
            this.Controls.Add(this.Pregunta);
            this.Controls.Add(this.Respuesta1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Preguntas";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Preguntas";
            this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.panel1_MouseMove);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button Respuesta1;
        private System.Windows.Forms.Label Pregunta;
        private System.Windows.Forms.Button Respuesta2;
        private System.Windows.Forms.Button Respuesta3;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label Titulo;
        private System.Windows.Forms.Button Salir_boton;
    }
}