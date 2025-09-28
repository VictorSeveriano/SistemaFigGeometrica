using System;

public class Retangulo : Forma //herdando da classe forma
{

    public double Largura { get; private set; }
    public double Altura { get; private set; }

    public Retangulo(double largura, double altura)
    {

        if (largura <= 0 || altura <= 0)
        {
            throw new ValorInvalidoException("A largura e a altura do retângulo devem ser valores positivos.");
        }
        Largura = largura; //valores sao atribuidos a largura e altura
        Altura = altura;
    }

    public override double Area()
    {
        return Largura * Altura;
    }

    public override double Perimetro()
    {
        return 2 * (Largura + Altura);
    }

    public override void Imprimir()
    {
        Console.WriteLine("Retângulo");
        Console.WriteLine($"Largura: {Largura}");
        Console.WriteLine($"Altura: {Altura}");
        Console.WriteLine($"Área: {Area():F2}");
        Console.WriteLine($"Perímetro: {Perimetro():F2}");
        Console.WriteLine("-----------------");
    }

    public static Retangulo operator +(Retangulo r1, Retangulo r2) // sobrecarga de operador
    {
        return new Retangulo(r1.Largura + r2.Largura, r1.Altura + r2.Altura);
    }
}