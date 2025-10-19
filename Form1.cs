using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Figuras
{
    public partial class Form1 : Form
    {
        Figura[] figuras;
        Random rnd; // generador aleatorio

        public Form1()
        {
            InitializeComponent();
            rnd = new Random(); // inicializamos el generador

            figuras = new Figura[3] 
            {
                new Circulo(60),
                new Rectangulo(30,50),
                new Cuadrado(45),
            };

        }

        private Color ColorAleatorio()
        {
            int r = rnd.Next(0, 256);
            int g = rnd.Next(0, 256);
            int b = rnd.Next(0, 256);

            // Evitar colores muy claros (casi blancos)
            if (r > 200 && g > 200 && b > 200)
       {
            r -= 50;
            g -= 50;
            b -= 50;
       }

       return Color.FromArgb(r, g, b);
       }

        private void button1_Click(object sender, EventArgs e)
        {
            Graphics gr = pictureBox1.CreateGraphics();
            int[] factores = { 1, 2, 3 }; // factores de crecimiento
            
            for (int i = 0; i < figuras.Length; i++) {
               Color color = ColorAleatorio();
               using (Pen pen = new Pen(color,3)) {
            figuras[i].Dibujar(pen, gr, i * 100, 50,factores[i]);
        }
    }

        }
    }
}
