using System;

abstract class FiguraGeometrica
{
    public abstract string Descripcion();
    public abstract double Area();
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
    public override string Descripcion()
    {
        return "Figura Geométrica: Cuadrilátero";
    }
    public override double Area()
    {
        return baseCuadrilatero * altura;
    }
}

class Triangulo : FiguraGeometrica
{
    private double baseTriangulo;
    private double altura;

    public Triangulo(double baseTriangulo, double altura)
    {
        this.baseTriangulo = baseTriangulo;
        this.altura = altura;
    }
    public override string Descripcion()
    {
        return "Figura Geométrica: Triángulo";
    }
    public override double Area()
    {
        return (baseTriangulo * altura) / 2;
    }
}

class Circulo : FiguraGeometrica
{
    private double radio;

    public Circulo(double radio)
    {
        this.radio = radio;
    }

    public override string Descripcion()
    {
        return "Figura Geométrica: Círculo";
    }
    public override double Area()
    {
        return Math.PI * (radio * radio);
    }
}

class Pentagono : FiguraGeometrica
{
    private double lado;

    public Pentagono(double lado)
    {
        this.lado = lado;
    }

    public override string Descripcion()
    {
        return "Figura Geométrica: Pentágono Regular";
    }
    public override double Area()
    {
        return (5 * Math.Pow(lado, 2)) / (4 * Math.Tan(Math.PI / 5));
    }
}

internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Seleccione una Figura Geométrica:");
        Console.WriteLine("1. Cuadrilátero");
        Console.WriteLine("2. Triángulo");
        Console.WriteLine("3. Círculo");
        Console.WriteLine("4. Pentágono");
        Console.Write("Ingrese un número entero del 1 al 4: ");

        string input = Console.ReadLine();
        if (!int.TryParse(input, out int opcion))
        {
            Console.WriteLine("❌ Error: Debes ingresar un número.");
            return;
        }

        FiguraGeometrica figura = null;

        switch (opcion)
        {
            case 1:
                Console.Write("Ingrese la base del Cuadrilátero: ");
                if (!double.TryParse(Console.ReadLine(), out double baseC)) return;
                Console.Write("Ingrese la altura del Cuadrilátero: ");
                if (!double.TryParse(Console.ReadLine(), out double alturaC)) return;
                figura = new Cuadrilatero(baseC, alturaC);
                break;

            case 2:
                Console.Write("Ingrese la base del Triángulo: ");
                if (!double.TryParse(Console.ReadLine(), out double baseT)) return;
                Console.Write("Ingrese la altura del Triángulo: ");
                if (!double.TryParse(Console.ReadLine(), out double alturaT)) return;
                figura = new Triangulo(baseT, alturaT);
                break;

            case 3:
                Console.Write("Ingrese el radio del Círculo: ");
                if (!double.TryParse(Console.ReadLine(), out double radio)) return;
                figura = new Circulo(radio);
                break;

            case 4:
                Console.Write("Ingrese el lado del Pentágono: ");
                if (!double.TryParse(Console.ReadLine(), out double lado)) return;
                figura = new Pentagono(lado);
                break;

            default:
                Console.WriteLine("❌ Opción no válida.");
                return;
        }

        Console.WriteLine("\n--- Resultado ---");
        Console.WriteLine(figura.Descripcion());
        Console.WriteLine($"Área: {figura.Area():F2}");
        Console.ReadKey();
    }
}
