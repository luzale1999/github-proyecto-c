using System;
using System.Drawing;

namespace Figuras
{
    public class Figura
    {
        public virtual void Dibujar(Pen pen, Graphics graphics, int x, int y, int factor)
        { 
            
        }
    }


    public class Rectangulo : Figura
    {
        protected int alto;
        protected int ancho;
        
        // Constructor
        public Rectangulo(int ancho, int alto) 
        {
            this.ancho = ancho;
            this.alto = alto;
        }

        public override void Dibujar(Pen pen, Graphics graphics, int x, int y, int factor)
        {
            Point[] points = new Point[4]
            { 
                new Point(x,y), 
                new Point(x+ancho*factor,y), 
                new Point(x+ancho*factor,y+alto*factor), 
                new Point(x,y+alto*factor) 
            };
            // DrawPolygon dibuja un poligono dado un conjunto de puntos y un lapiz
            graphics.DrawPolygon(pen, points);
        }
    }

    public class Cuadrado : Rectangulo
    {
        // Constructor. Un cuadrado es un rectangulo con ancho = alto
        public Cuadrado(int lado) : base(lado,lado)
        {
        }
    }


    public class Circulo : Figura
    {
        private int radio;

        // Constructor
        public Circulo(int radio)
        {
            this.radio= radio;
        }

        public override void Dibujar(Pen pen, Graphics graphics, int x, int y, int factor)
        {
            graphics.DrawEllipse(pen,x,y, radio*factor, radio*factor);
        }
    }

    public class TrianguloIsosceles : Figura
    {
        protected int baseTri;
        protected int alturaTri;
        
        // Constructor
        public TrianguloIsosceles(int baseTri, int alturaTri) 
        {
            this.baseTri = baseTri;
            this.alturaTri = alturaTri;
           
        }

        public override void Dibujar(Pen pen, Graphics graphics, int x, int y, int factor)
        {
            PointF[] points = new PointF[3]
            { 
                new PointF(x, y + alturaTri * factor),                     // vértice inferior izquierdo
                new PointF(x + baseTri * factor, y + alturaTri * factor), // vértice inferior derecho
                new PointF(x + (baseTri * factor) / 2f, y)                 // vértice superior 
            };
            // DrawPolygon dibuja un poligono dado un conjunto de puntos y un lapiz
            graphics.DrawPolygon(pen, points);
        }
    }

    public class TrianguloEquilatero : Figura
    {
        protected int lado;

        public TrianguloEquilatero(int lado)
        {
            this.lado = lado;
        }

        public override void Dibujar(Pen pen, Graphics graphics, int x, int y, int factor)
        {
            // Altura del triángulo equilátero
           float altura = (float)(lado * Math.Sqrt(3) / 2 * factor);

            PointF[] points = new PointF[3]
            {
                new PointF(x, y + altura ),                 // vértice inferior izquierdo
                new PointF(x + lado * factor, y + altura), // vértice inferior derecho
                new PointF(x + (lado * factor) / 2f, y)                     // vértice superior
            };

            // Dibujar el triángulo
            graphics.DrawPolygon(pen, points);
        }
    }

}
