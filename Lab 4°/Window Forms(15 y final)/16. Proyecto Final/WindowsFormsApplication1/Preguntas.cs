using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using WindowsFormsApplication1;

namespace Proyecto_Final
{
    public partial class Preguntas : Form
    {
        int puntaje;
        Point ubicacion;
        List<int> lista = new List<int>() { 1, 2, 3 };
        public Preguntas(int puntos_anteriores)
        {
            InitializeComponent();
            panel1.Visible = false;
            puntaje = puntos_anteriores;
        }

        private void boton1_Click(object sender, EventArgs e)
        {
            ubicacion = Cursor.Position;
            panel1.Visible = true;
        }

        private void GenerarPrguntas()
        {
            StreamReader lector = new StreamReader("Preguntas.txt");

            Random n_pre = new Random();
            int numeropregunta = n_pre.Next(0, 3);
            string pre;

            for (int i = 0; i < (numeropregunta - 1); i++)
            {
                pre = lector.ReadLine();
            }
            pre = lector.ReadLine();
            Pregunta.Text = pre;

            switch (numeropregunta)
            {
                case 0:
                    for (int i = 0; i < (3 - numeropregunta); i++)
                    {
                        lector.ReadLine();
                    }
                    Respuesta1.Text = lector.ReadLine();
                    Respuesta2.Text = lector.ReadLine();
                    Respuesta3.Text = lector.ReadLine();
                    break;

                case 1:
                    for (int i = 0; i < (6 - numeropregunta); i++)
                    {
                        lector.ReadLine();
                    }
                    Respuesta1.Text = lector.ReadLine();
                    Respuesta2.Text = lector.ReadLine();
                    Respuesta3.Text = lector.ReadLine();
                    break;

                case 2:
                    for (int i = 0; i < (9 - numeropregunta); i++)
                    {
                        lector.ReadLine();
                    }
                    Respuesta1.Text = lector.ReadLine();
                    Respuesta2.Text = lector.ReadLine();
                    Respuesta3.Text = lector.ReadLine();
                    break;

                case 3:
                    for (int i = 0; i < (12 - numeropregunta); i++)
                    {
                        lector.ReadLine();
                    }
                    Respuesta1.Text = lector.ReadLine();
                    Respuesta2.Text = lector.ReadLine();
                    Respuesta3.Text = lector.ReadLine();
                    break;
            }
        }

        private void Salir_boton_Click(object sender, EventArgs e)
        {
            Random r = new Random();
            int siguiente_nivel = r.Next(1, 3);
            switch (siguiente_nivel)
            {
                case 1:
                    lista.Remove(1);
                    Nivel_1 nivel_1 = new Nivel_1(puntaje, lista);
                    nivel_1.Show();
                    break;

                case 2:
                    lista.Remove(2);
                    Nivel_2 nivel_2 = new Nivel_2(puntaje, lista);
                    nivel_2.Show();
                    break;

                case 3:
                    lista.Remove(3);
                    Nivel_3 nivel_3 = new Nivel_3(puntaje, lista);
                    nivel_3.Show();
                    break;
            }
            this.Hide();
        }

        private void panel1_MouseMove(object sender, MouseEventArgs e)
        {
            Cursor.Position = ubicacion;
        }
    }
}
