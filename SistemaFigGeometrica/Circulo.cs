using System;
using System.Runtime.Intrinsics.X86;

public class Circulo : Forma // herda a classe abstrata forma
{

    public double Raio { get; private set; }


    public Circulo(double raio) // chama um novo obj circulo quando criado
    {

        if (raio <= 0)
        {
            // se o valor for invalido chama o exception
            throw new ValorInvalidoException("O raio do círculo deve ser um valor positivo.");
        }

        Raio = raio; // valor é atribuido a raio
    }

    public override double Area() // definindo o metodo abstrato area  da classe forma
    {
        return Math.PI * Raio * Raio;
    }

    public override double Perimetro() // definindo o metodo abstrato perimetro da classe forma
    {
        return 2 * Math.PI * Raio;
    }

    public override void Imprimir() // definindo o metodo abstrato perimetro da classe forma e da interface
    {
        Console.WriteLine("Círculo");
        Console.WriteLine($"Raio: {Raio}");
        Console.WriteLine($"Área: {Area():F2}");
        Console.WriteLine($"Perímetro: {Perimetro():F2}");
        Console.WriteLine("---------------");
    }

    // sobrecarga de operador, permitindo somar dois obj e retorna um novo obj
    public static Circulo operator +(Circulo c1, Circulo c2)
    {
        return new Circulo(c1.Raio + c2.Raio);
    }
}