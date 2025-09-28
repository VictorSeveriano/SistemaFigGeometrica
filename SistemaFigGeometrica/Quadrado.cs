using System;

public class Quadrado : Retangulo // classe quadrado que herda de retangulo
{
    public double Lado { get; private set; }
    public Quadrado(double lado) : base(lado, lado)
    {
        if (lado <= 0)
        {
            throw new ValorInvalidoException("O lado do quadrado deve ser um valor positivo.");
        }
        Lado = lado; //valor é atribuido a lado
    }

    public override double Area()
    {
        return Lado * Lado;
    }

    public override void Imprimir()
    {
        Console.WriteLine("Quadrado");
        Console.WriteLine($"Lado: {Lado}");
        Console.WriteLine($"Área: {Area():F2}");
        Console.WriteLine($"Perímetro: {Perimetro():F2}");
        Console.WriteLine("----------------");
    }

    public static Quadrado operator +(Quadrado q1, Quadrado q2)
    {
        return new Quadrado(q1.Lado + q2.Lado);
    }
}
