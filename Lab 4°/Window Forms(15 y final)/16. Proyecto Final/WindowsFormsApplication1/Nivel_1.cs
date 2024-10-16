using Proyecto_Final;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    public partial class Nivel_1 : Form
    {

        int puntaje;
        Point ubicacion;
        public Nivel_1(int puntaje_anterior, List<int> lista)
        {
           
            InitializeComponent();
            Cursor.Position = PointToScreen(new Point(27, 245));
            Puntos.Text = puntaje_anterior.ToString();
            puntaje = 0;
            contrato_1.Visible = true;
            contrato_2.Visible = true;
            contrato_3.Visible = true;

        }

        private void Nivel_1_KeyDown(object sender, KeyEventArgs e)
        {

            if (e.KeyCode == Keys.Escape)
            {
                ubicacion = Cursor.Position;
                panel1.Visible = true;
                Reanudar.Visible = true;
                Salir.Visible = true;

            }
        }

        private void Nivel_1_MouseMove(object sender, MouseEventArgs e)
        {
          
            //J1.Location = new Point(Cursor.Position.X, Cursor.Position.Y);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Agradecedimiento agradecedimiento = new Agradecedimiento();
            agradecedimiento.Show();
            this.Hide();
        }

        private void Salir_Click(object sender, EventArgs e)
        {
            Menu menu = new Menu();
            menu.Show();
            this.Hide();
        }

        private void Reanudar_Click(object sender, EventArgs e)
        {
            panel1.Visible = false;
            Reanudar.Visible = false;
            Salir.Visible = false;
            this.Focus();
        }

        private void pared_MouseEnter(object sender, EventArgs e)
        {
            Cursor.Position = PointToScreen(new Point(27, 245));
            int puntos = int.Parse(Puntos.Text);
            Puntos.Text = (puntos - 100).ToString();
        }
                
        private void contrato_1_MouseEnter(object sender, EventArgs e)
        {
            puntaje = 100;
            int puntos = int.Parse(Puntos.Text);
            Puntos.Text = (puntos + puntaje).ToString();
            contrato_1.Visible = false;
        }

        private void contrato_2_MouseEnter(object sender, EventArgs e)
        {
            puntaje = 200;
            int puntos = int.Parse(Puntos.Text);
            Puntos.Text = (puntos + puntaje).ToString();
            contrato_2.Visible = false;
        }
        private void contrato_3_MouseEnter(object sender, EventArgs e)
        {
            puntaje = 300;
            int puntos = int.Parse(Puntos.Text);
            Puntos.Text = (puntos + puntaje).ToString();
            contrato_3.Visible = false;
        }
        private void final_MouseEnter(object sender, EventArgs e)
        {
            int puntos = int.Parse(Puntos.Text);
            Preguntas Preguntas = new Preguntas(puntos);
            Preguntas.Show();
            this.Hide();
        }

        

        private void panel1_MouseMove(object sender, MouseEventArgs e)
        {
            Cursor.Position = ubicacion;
        }

    }
}
