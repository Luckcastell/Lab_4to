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
    public partial class Nivel_3 : Form
    {
        int puntaje;
        Point ubicacion;
        public Nivel_3(int puntos_anteriores, List<int> lista)
        {
            InitializeComponent();
            Cursor.Position = PointToScreen(new Point(11, 48));
            puntaje = 0;
            Puntos.Text = puntos_anteriores.ToString();
            contrato_1.Visible = true;
            contrato_2.Visible = true;
            contrato_3.Visible = true;
        }

        private void pared_MouseEnter(object sender, EventArgs e)
        {
            Cursor.Position = PointToScreen(new Point(11, 48));
            int puntos = int.Parse(Puntos.Text);
            Puntos.Text = (puntos - 100).ToString();
        }

        private void Nivel_3_KeyDown(object sender, KeyEventArgs e)
        {

            if (e.KeyCode == Keys.Escape)
            {
                ubicacion = Cursor.Position;
                panel1.Visible = true;
                Reanudar.Visible = true;
                Salir.Visible = true;

            }
        }

        private void Salir_MouseClick(object sender, MouseEventArgs e)
        {
            Menu menu = new Menu();
            menu.Show();
            this.Hide();
        }

        private void Reanudar_MouseClick(object sender, MouseEventArgs e)
        {
            panel1.Visible = false;
            Reanudar.Visible = false;
            Salir.Visible = false;
            this.Focus();
        }
        

        private void final_MouseEnter(object sender, EventArgs e)
        {
            int puntos = int.Parse(Puntos.Text);
            Preguntas Preguntas = new Preguntas(puntos);
            Preguntas.Show();
            this.Hide();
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

        private void contrato_4_MouseEnter(object sender, EventArgs e)
        {
            puntaje = 400;
            int puntos = int.Parse(Puntos.Text);
            Puntos.Text = (puntos + puntaje).ToString();
            contrato_4.Visible = false;
        }

        private void panel1_MouseMove(object sender, MouseEventArgs e)
        {
            Cursor.Position = ubicacion;
        }

      
    }
}
