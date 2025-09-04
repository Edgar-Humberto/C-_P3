using _4JLSC_EdgarRamos_04;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace _4JLSC_EdgarRamos_04
{
    abstract class FiguraGeometrica
    {
        public abstract string Description();
        public abstract double Area();
        public abstract double Perimetro();
    }

    class Cuadrilatero : FiguraGeometrica
    {
        private double baseCuadrilatero;
        private double altura;

        public Cuadrilatero(double baseCuadrilatero, double altura)
        {
            this.baseCuadrilatero = baseCuadrilatero;
            this.altura = altura;
        }

        public override string Description()
        {
            if (baseCuadrilatero == altura)
                return "Figura geometrica: Cuadrado";
            else
                return "Figura geometrica: Rectangulo";
        }

        public override double Area()
        {
            return baseCuadrilatero * altura;
        }

        public override double Perimetro()
        {
            return 2 * (baseCuadrilatero + altura);
        }

        public double Diagonal()
        {
            return Math.Sqrt(Math.Pow(baseCuadrilatero, 2) + Math.Pow(altura, 2));
        }
    }

    class Triangulo : FiguraGeometrica
    {
        private double baseTriangulo;
        private double altura;
        private double lado1, lado2, lado3;
        private bool tieneLados;

        public Triangulo(double baseTriangulo, double altura)
        {
            this.baseTriangulo = baseTriangulo;
            this.altura = altura;
            this.tieneLados = false;
        }

        public Triangulo(double baseTriangulo, double altura, double l1, double l2, double l3)
        {
            this.baseTriangulo = baseTriangulo;
            this.altura = altura;
            this.lado1 = l1;
            this.lado2 = l2;
            this.lado3 = l3;
            this.tieneLados = true;
        }

        public override string Description()
        {
            return "Figura geometrica: Triangulo";
        }

        public override double Area()
        {
            return (baseTriangulo * altura) / 2;
        }

        public override double Perimetro()
        {
            if (tieneLados)
            {
                return lado1 + lado2 + lado3;
            }
            else
            {
                // si no tiene lados, asumimos triangulo rectangulo
                double hip = Math.Sqrt(Math.Pow(baseTriangulo, 2) + Math.Pow(altura, 2));
                return baseTriangulo + altura + hip;
            }
        }

        public string TipoTriangulo()
        {
            if (tieneLados)
            {
                if (lado1 == lado2 && lado2 == lado3)
                    return "Equilatero";
                else if (lado1 == lado2 || lado1 == lado3 || lado2 == lado3)
                    return "Isoceles";
                else
                    return "Escaleno";
            }
            return "Rectangulo (asumido con base y altura)";
        }
    }

    class Circulo : FiguraGeometrica
    {
        private double radio;

        public Circulo(double radio)
        {
            this.radio = radio;
        }

        public override string Description()
        {
            return "Figura geometrica: Circulo";
        }

        public override double Area()
        {
            return Math.PI * Math.Pow(radio, 2);
        }

        public override double Perimetro()
        {
            return 2 * Math.PI * radio;
        }

        public double Diametro()
        {
            return 2 * radio;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Seleccione una Figura Geometrica");
            Console.WriteLine("1. Cuadrilatero");
            Console.WriteLine("2. Triangulo");
            Console.WriteLine("3. Circulo");
            Console.WriteLine("Ingrese un numero entero del 1 al 3:");

            if (!int.TryParse(Console.ReadLine(), out int opcion))
            {
                Console.WriteLine("Error: Debes ingresar un numero entero.");
                return;
            }

            FiguraGeometrica figura = null;

            switch (opcion)
            {
                case 1:
                    Console.WriteLine("Ingrese la base del Cuadrilatero:");
                    if (!double.TryParse(Console.ReadLine(), out double baseC) || baseC <= 0)
                    {
                        Console.WriteLine("Error: valor invalido.");
                        return;
                    }

                    Console.WriteLine("Ingrese la altura del Cuadrilatero:");
                    if (!double.TryParse(Console.ReadLine(), out double alturaC) || alturaC <= 0)
                    {
                        Console.WriteLine("Error: valor invalido.");
                        return;
                    }

                    figura = new Cuadrilatero(baseC, alturaC);
                    break;

                case 2:
                    Console.WriteLine("Ingrese la base del Triangulo:");
                    if (!double.TryParse(Console.ReadLine(), out double baseT) || baseT <= 0)
                    {
                        Console.WriteLine("Error: valor invalido.");
                        return;
                    }

                    Console.WriteLine("Ingrese la altura del Triangulo:");
                    if (!double.TryParse(Console.ReadLine(), out double alturaT) || alturaT <= 0)
                    {
                        Console.WriteLine("Error: valor invalido.");
                        return;
                    }

                    Console.WriteLine("Desea ingresar los 3 lados para calcular tipo y perimetro exacto? (s/n):");
                    string respuesta = Console.ReadLine().Trim().ToLower();

                    if (respuesta == "s")
                    {
                        Console.WriteLine("Ingrese lado 1:");
                        if (!double.TryParse(Console.ReadLine(), out double l1) || l1 <= 0) return;
                        Console.WriteLine("Ingrese lado 2:");
                        if (!double.TryParse(Console.ReadLine(), out double l2) || l2 <= 0) return;
                        Console.WriteLine("Ingrese lado 3:");
                        if (!double.TryParse(Console.ReadLine(), out double l3) || l3 <= 0) return;

                        figura = new Triangulo(baseT, alturaT, l1, l2, l3);
                    }
                    else
                    {
                        figura = new Triangulo(baseT, alturaT);
                    }
                    break;

                case 3:
                    Console.WriteLine("Ingrese el radio del Circulo:");
                    if (!double.TryParse(Console.ReadLine(), out double radio) || radio <= 0)
                    {
                        Console.WriteLine("Error: valor invalido.");
                        return;
                    }
                    figura = new Circulo(radio);
                    break;

                default:
                    Console.WriteLine("Opcion no valida. Debes elegir entre 1 y 3.");
                    return;
            }

            Console.WriteLine();
            Console.WriteLine(figura.Description());
            Console.WriteLine("Area: " + figura.Area().ToString("0.00"));
            Console.WriteLine("Perimetro: " + figura.Perimetro().ToString("0.00"));

            if (figura is Cuadrilatero c)
            {
                Console.WriteLine("Diagonal: " + c.Diagonal().ToString("0.00"));
            }
            else if (figura is Circulo cir)
            {
                Console.WriteLine("Diametro: " + cir.Diametro().ToString("0.00"));
            }
            else if (figura is Triangulo t)
            {
                Console.WriteLine("Tipo de triangulo: " + t.TipoTriangulo());
            }
        }
    }
}