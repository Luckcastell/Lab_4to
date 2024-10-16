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
    public partial class Menu : Form
    {
        int puntaje = 0;
        List<int> lista = new List<int>() { 1, 2, 3 };

        public Menu()
        {
            InitializeComponent();
        }


        private void boton_salir_MouseClick(object sender, MouseEventArgs e)
        {
            Application.Exit();
        }

    
        private void boton_jugar_MouseClick(object sender, MouseEventArgs e)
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
    }
}
