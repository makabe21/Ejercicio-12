using System;
using System.Collections.Generic;

// ===============================
// EJERCICIO 1: FIGURAS GEOMÉTRICAS
// ===============================
class Figura
{
    // Método virtual que será sobrescrito por las clases hijas
    public virtual double CalcularArea()
    {
        return 0;
    }
}

class Triangulo : Figura
{
    public double Base { get; set; }
    public double Altura { get; set; }

    public Triangulo(double b, double h)
    {
        Base = b;
        Altura = h;
    }

    // Sobrescribimos el método CalcularArea
    public override double CalcularArea()
    {
        return (Base * Altura) / 2;
    }
}

class Rectangulo : Figura
{
    public double Ancho { get; set; }
    public double Alto { get; set; }

    public Rectangulo(double ancho, double alto)
    {
        Ancho = ancho;
        Alto = alto;
    }

    public override double CalcularArea()
    {
        return Ancho * Alto;
    }
}

class Circulo : Figura
{
    public double Radio { get; set; }

    public Circulo(double radio)
    {
        Radio = radio;
    }

    public override double CalcularArea()
    {
        return Math.PI * Radio * Radio;
    }
}

// =====================================
// EJERCICIO 2: CATÁLOGO DE PRODUCTOS
// =====================================
class Producto
{
    public string Nombre { get; set; }

    public Producto(string nombre)
    {
        Nombre = nombre;
    }

    // Método virtual
    public virtual void MostrarDescripcion()
    {
        Console.WriteLine("Producto genérico sin descripción.");
    }
}

class Electronico : Producto
{
    public Electronico(string nombre) : base(nombre) { }

    public override void MostrarDescripcion()
    {
        Console.WriteLine($"{Nombre}: Dispositivo electrónico con garantía de 1 año.");
    }
}

class Alimento : Producto
{
    public Alimento(string nombre) : base(nombre) { }

    public override void MostrarDescripcion()
    {
        Console.WriteLine($"{Nombre}: Producto alimenticio, conservar en un lugar fresco.");
    }
}

class Ropa : Producto
{
    public Ropa(string nombre) : base(nombre) { }

    public override void MostrarDescripcion()
    {
        Console.WriteLine($"{Nombre}: Prenda de vestir, disponible en varias tallas.");
    }
}

// =====================================
// EJERCICIO 3: SISTEMA DE PAGOS
// =====================================
class Pago
{
    public double Monto { get; set; }

    public Pago(double monto)
    {
        Monto = monto;
    }

    // Método virtual
    public virtual void Procesar()
    {
        Console.WriteLine("Procesando pago genérico...");
    }
}

class PagoEfectivo : Pago
{
    public PagoEfectivo(double monto) : base(monto) { }

    public override void Procesar()
    {
        Console.WriteLine($"Pago en efectivo de Q{Monto} confirmado sin comisiones.");
    }
}

class PagoTarjeta : Pago
{
    public string NumeroTarjeta { get; set; }

    public PagoTarjeta(double monto, string numeroTarjeta) : base(monto)
    {
        NumeroTarjeta = numeroTarjeta;
    }

    public override void Procesar()
    {
        Console.WriteLine($"Pago con tarjeta {NumeroTarjeta} por Q{Monto} autorizado.");
    }
}

class PagoTransferencia : Pago
{
    public string Banco { get; set; }

    public PagoTransferencia(double monto, string banco) : base(monto)
    {
        Banco = banco;
    }

    public override void Procesar()
    {
        Console.WriteLine($"Pago por transferencia desde {Banco} por Q{Monto} procesado correctamente.");
    }
}

// =====================================
// PROGRAMA PRINCIPAL
// =====================================
class Program
{
    static void Main()
    {
        Console.WriteLine("=== FIGURAS GEOMÉTRICAS ===");
        List<Figura> figuras = new List<Figura>()
        {
            new Triangulo(10, 5),
            new Rectangulo(4, 6),
            new Circulo(3)
        };

        foreach (var figura in figuras)
        {
            Console.WriteLine($"Área: {figura.CalcularArea():0.00}");
        }

        Console.WriteLine("\n=== CATÁLOGO DE PRODUCTOS ===");
        List<Producto> productos = new List<Producto>()
        {
            new Electronico("Teléfono"),
            new Alimento("Pan Integral"),
            new Ropa("Camisa")
        };

        foreach (var producto in productos)
        {
            producto.MostrarDescripcion();
        }

        Console.WriteLine("\n=== SISTEMA DE PAGOS ===");
        List<Pago> pagos = new List<Pago>()
        {
            new PagoEfectivo(200),
            new PagoTarjeta(450, "1234-5678-9012-3456"),
            new PagoTransferencia(1000, "Banco Industrial")
        };

        foreach (var pago in pagos)
        {
            pago.Procesar();
        }
    }
}
