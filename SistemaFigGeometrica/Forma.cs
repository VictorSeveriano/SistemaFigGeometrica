//classe abstrata forma, e estrutura comum das formas

public abstract class Forma : Imprimivel
{
    public abstract double Area();      //metodo abstrato para calcular a área.
    public abstract double Perimetro(); //metodo abstrato para calcular o perímetro
    public abstract void Imprimir();  //declerando o metodo abstrato imrpimir
}