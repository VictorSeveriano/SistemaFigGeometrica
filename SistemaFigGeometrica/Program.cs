using System;
using System.Collections.Generic;
using System.Globalization;

class Program
{
    static void Main(string[] args)
    {
        // criaçao de listas para armazenar as formas 
        List<Circulo> circulos = new List<Circulo>();
        List<Retangulo> retangulos = new List<Retangulo>();
        List<Quadrado> quadrados = new List<Quadrado>();

        Console.WriteLine("Sistema de Figuras Geométricas by CTURB");

        // metodo para cadastrar as formas
        CadastrarFormas("Círculo", () => new Circulo(ValorValido("Digite o raio do círculo: ")), circulos);
        CadastrarFormas("Retângulo", () => new Retangulo(
            ValorValido("Digite a largura do retângulo: "),
            ValorValido("Digite a altura do retângulo: ")), retangulos);
        CadastrarFormas("Quadrado", () => new Quadrado(ValorValido("Digite o lado do quadrado: ")), quadrados);

        Console.WriteLine("\nFiguras Cadastradas");
        ImprimirFormas(circulos, "Círculo");
        ImprimirFormas(retangulos, "Retângulo");
        ImprimirFormas(quadrados, "Quadrado");

        //escolha do usuario se quer somar ou nao
        string continuar = SimOuNao("\nDeseja realizar soma de formas do mesmo tipo? (s/n): ");
        while (continuar == "s")
        {

            Console.WriteLine("\nEscolha o tipo de figura para somar:");
            Console.WriteLine("1 - Círculo");
            Console.WriteLine("2 - Retângulo");
            Console.WriteLine("3 - Quadrado");
            Console.Write("Opção: ");
            string tipo = Console.ReadLine()?.Trim();

            //pela escolha do usuario, chama o metodo soma e utiliza a sobrecarga de cada classe
            if (tipo == "1") SomarFormas(circulos, (a, b) => a + b);
            else if (tipo == "2") SomarFormas(retangulos, (a, b) => a + b);
            else if (tipo == "3") SomarFormas(quadrados, (a, b) => a + b);
            else Console.WriteLine("Opção inválida, escolha novamente");
            continuar = SimOuNao("\nDeseja realizar outra soma? (s/n): ");
        }

        Console.WriteLine("\nFim do programa. Pressione qualquer tecla para sair...");
        Console.ReadKey();
    }

    //metodo para cadastarr as formas e adicionar na sua lista
    static void CadastrarFormas<T>(string nome, Func<T> criar, List<T> lista) where T : Forma
    {
        Console.WriteLine($"\nCadastro de {nome}s:");
        while (true)
        {
            lista.Add(criar());
            if (SimOuNao($"Deseja cadastrar outro {nome.ToLower()}? (s/n): ") == "n") break;
        }
    }

    static void ImprimirFormas<T>(List<T> lista, string nome) where T : Imprimivel //imprime as formas de uma lista x
    {
        for (int i = 0; i < lista.Count; i++)
        {
            Console.WriteLine($"\n{nome} #{i}");
            lista[i].Imprimir();
        }
    }

    static void SomarFormas<T>(List<T> lista, Func<T, T, T> soma) where T : Forma   //metodo para somar formas 
    {
        if (lista.Count < 2)
        {
            Console.WriteLine("Não há figuras suficientes.");
            return;
        }

        MostrarListaComIndices(lista);
        int[] indices = IndiceProg("Digite os índices das formas que deseja somar: ", lista.Count);

        // Começa com a primeira forma escolhida como o resultado inicial.
        T resultado = lista[indices[0]];
        for (int i = 1; i < indices.Length; i++)
            resultado = soma(resultado, lista[indices[i]]);

        Console.WriteLine("\nResultado da soma:");
        resultado.Imprimir();
    }

    static string SimOuNao(string sn) //// Le a entrada, remove espaços
    {
        while (true)
        {
            Console.Write(sn);
            string input = (Console.ReadLine() ?? "").Trim().ToLower();
            if (input == "s" || input == "n") return input;
            Console.WriteLine("Entrada inválida, digite 's' para sim ou 'n' para não.");
        }
    }

    static double ValorValido(string valorv) //pede ao usuario um valor valido 
    {
        while (true)
        {
            Console.Write(valorv);
            string vv = Console.ReadLine();
            if (double.TryParse(vv, NumberStyles.Float, CultureInfo.CurrentCulture, out double val))
            {
                if (val > 0) return val;
                Console.WriteLine("Valor inválido: deve ser maior que zero.");
            }
            else Console.WriteLine("Valor inválido, insira um número válido.");
        }
    }

    static int[] IndiceProg(string ip, int maxExclusive) //solicita o usuario os indices separados
    {
        while (true)
        {
            Console.Write(ip);
            string entrada = Console.ReadLine() ?? "";
            var tokens = entrada.Split(new[] { ' ', ',', ';' }, StringSplitOptions.RemoveEmptyEntries);

            var list = new List<int>();
            foreach (var t in tokens)
            {
                if (!int.TryParse(t, out int idx) || idx < 0 || idx >= maxExclusive)
                {
                    Console.WriteLine("Informe pelo menos dois índices válidos.");
                    list.Clear();
                    break;
                }
                list.Add(idx);
            }

            // Garante que o usuário tenha inserido pelo menos dois índices válidos antes de retornar.
            if (list.Count >= 2) return list.ToArray();
        }
    }

    // metodo que mostra a lista com seus indices
    static void MostrarListaComIndices<T>(List<T> lista) where T : Imprimivel
    {
        for (int i = 0; i < lista.Count; i++)
        {
            Console.WriteLine($"\n[{i}]");
            lista[i].Imprimir();
        }
    }
}