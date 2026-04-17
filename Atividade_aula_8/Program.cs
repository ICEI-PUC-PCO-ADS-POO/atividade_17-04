using System;
using System.Collections.Generic;
using ExerciciosPOO.Exercicio1;
using ExerciciosPOO.Exercicio2;
using ExerciciosPOO.Exercicio3;
using ExerciciosPOO.Exercicio4;

class Program
{
    static void Main(string[] args)
    {
        int opcao;

        do
        {
            Console.Clear();
            Console.WriteLine("===== MENU DE EXERCICIOS =====");
            Console.WriteLine("1 - Exercicio 1: Sobrecarga de Metodos");
            Console.WriteLine("2 - Exercicio 2: Coercao Implicita");
            Console.WriteLine("3 - Exercicio 3: Coercao Explicita");
            Console.WriteLine("4 - Exercicio 4: Polimorfismo com Heranca");
            Console.WriteLine("0 - Sair");
            Console.Write("Escolha uma opcao: ");

            opcao = int.Parse(Console.ReadLine());

            Console.Clear();

            switch (opcao)
            {
                case 1:
                    ExecutarExercicio1();
                    break;

                case 2:
                    ExecutarExercicio2();
                    break;

                case 3:
                    ExecutarExercicio3();
                    break;

                case 4:
                    ExecutarExercicio4();
                    break;

                case 0:
                    Console.WriteLine("Encerrando o programa...");
                    break;

                default:
                    Console.WriteLine("Opcao invalida.");
                    break;
            }

            if (opcao != 0)
            {
                Console.WriteLine();
                Console.WriteLine("Pressione qualquer tecla para voltar ao menu...");
                Console.ReadKey();
            }

        } while (opcao != 0);
    }

    static void ExecutarExercicio1()
    {
        Operacoes op = new Operacoes();

        Console.WriteLine("=== EXERCICIO 1: SOBRECARGA DE METODOS ===");
        Console.WriteLine("1 - Somar 2 numeros inteiros");
        Console.WriteLine("2 - Mostrar o maior entre 3 numeros inteiros");
        Console.WriteLine("3 - Multiplicar 2 numeros decimais");
        Console.Write("Escolha uma opcao: ");

        int opcao = int.Parse(Console.ReadLine());
        Console.WriteLine();

        switch (opcao)
        {
            case 1:
                Console.Write("Digite o primeiro numero inteiro: ");
                int a = int.Parse(Console.ReadLine());

                Console.Write("Digite o segundo numero inteiro: ");
                int b = int.Parse(Console.ReadLine());

                Console.WriteLine("Resultado: " + op.Calcular(a, b));
                break;

            case 2:
                Console.Write("Digite o primeiro numero inteiro: ");
                int x = int.Parse(Console.ReadLine());

                Console.Write("Digite o segundo numero inteiro: ");
                int y = int.Parse(Console.ReadLine());

                Console.Write("Digite o terceiro numero inteiro: ");
                int z = int.Parse(Console.ReadLine());

                Console.WriteLine("Maior numero: " + op.Calcular(x, y, z));
                break;

            case 3:
                Console.Write("Digite o primeiro numero decimal: ");
                double d1 = double.Parse(Console.ReadLine());

                Console.Write("Digite o segundo numero decimal: ");
                double d2 = double.Parse(Console.ReadLine());

                Console.WriteLine("Resultado: " + op.Calcular(d1, d2));
                break;

            default:
                Console.WriteLine("Opcao invalida.");
                break;
        }
    }

    static void ExecutarExercicio2()
    {
        ConversorValores conv = new ConversorValores();

        Console.WriteLine("=== EXERCICIO 2: COERCAO IMPLICITA ===");
        Console.WriteLine("1 - Somar float com int e retornar double");
        Console.WriteLine("2 - Exibir valor inteiro em texto");
        Console.Write("Escolha uma opcao: ");

        int opcao = int.Parse(Console.ReadLine());
        Console.WriteLine();

        switch (opcao)
        {
            case 1:
                Console.Write("Digite um numero float: ");
                float numeroFloat = float.Parse(Console.ReadLine());

                Console.Write("Digite um numero inteiro: ");
                int numeroInt = int.Parse(Console.ReadLine());

                double resultado = conv.Somar(numeroFloat, numeroInt);
                Console.WriteLine("Resultado: " + resultado);
                break;

            case 2:
                Console.Write("Digite um numero inteiro: ");
                int valor = int.Parse(Console.ReadLine());

                Console.WriteLine(conv.Exibir(valor));
                break;

            default:
                Console.WriteLine("Opcao invalida.");
                break;
        }
    }

    static void ExecutarExercicio3()
    {
        CastingExemplo cast = new CastingExemplo();

        Console.WriteLine("=== EXERCICIO 3: COERCAO EXPLICITA ===");
        Console.WriteLine("1 - Dividir int por float e converter para int");
        Console.WriteLine("2 - Transformar object em string");
        Console.Write("Escolha uma opcao: ");

        int opcao = int.Parse(Console.ReadLine());
        Console.WriteLine();

        switch (opcao)
        {
            case 1:
                Console.Write("Digite um numero inteiro: ");
                int numero1 = int.Parse(Console.ReadLine());

                Console.Write("Digite um numero float: ");
                float numero2 = float.Parse(Console.ReadLine());

                Console.WriteLine("Resultado convertido para int: " + cast.Dividir(numero1, numero2));
                break;

            case 2:
                Console.WriteLine("Escolha o tipo do objeto:");
                Console.WriteLine("1 - Texto");
                Console.WriteLine("2 - Numero inteiro");
                Console.Write("Opcao: ");
                int tipo = int.Parse(Console.ReadLine());

                object valor;

                if (tipo == 1)
                {
                    Console.Write("Digite um texto: ");
                    valor = Console.ReadLine();
                }
                else
                {
                    Console.Write("Digite um numero inteiro: ");
                    valor = int.Parse(Console.ReadLine());
                }

                Console.WriteLine(cast.Transformar(valor));
                break;

            default:
                Console.WriteLine("Opcao invalida.");
                break;
        }
    }

    static void ExecutarExercicio4()
    {
        List<Forma> formas = new List<Forma>();
        int opcao;

        do
        {
            Console.WriteLine("=== EXERCICIO 4: POLIMORFISMO COM HERANCA ===");
            Console.WriteLine("1 - Adicionar retangulo");
            Console.WriteLine("2 - Adicionar circulo");
            Console.WriteLine("3 - Listar formas e calcular areas");
            Console.WriteLine("0 - Voltar ao menu principal");
            Console.Write("Escolha uma opcao: ");

            opcao = int.Parse(Console.ReadLine());
            Console.WriteLine();

            switch (opcao)
            {
                case 1:
                    Console.Write("Digite a altura do retangulo: ");
                    double altura = double.Parse(Console.ReadLine());

                    Console.Write("Digite a largura do retangulo: ");
                    double largura = double.Parse(Console.ReadLine());

                    formas.Add(new Retangulo(altura, largura));
                    Console.WriteLine("Retangulo adicionado com sucesso.");
                    break;

                case 2:
                    Console.Write("Digite o raio do circulo: ");
                    double raio = double.Parse(Console.ReadLine());

                    formas.Add(new Circulo(raio));
                    Console.WriteLine("Circulo adicionado com sucesso.");
                    break;

                case 3:
                    if (formas.Count == 0)
                    {
                        Console.WriteLine("Nenhuma forma foi cadastrada.");
                    }
                    else
                    {
                        foreach (Forma forma in formas)
                        {
                            Console.WriteLine("Area: " + forma.CalcularArea());

                            if (forma is Retangulo)
                            {
                                Console.WriteLine("Tipo: Retangulo");
                            }
                            else if (forma is Circulo)
                            {
                                Console.WriteLine("Tipo: Circulo");
                            }

                            Console.WriteLine();
                        }
                    }
                    break;

                case 0:
                    Console.WriteLine("Voltando ao menu principal...");
                    break;

                default:
                    Console.WriteLine("Opcao invalida.");
                    break;
            }

            if (opcao != 0)
            {
                Console.WriteLine("Pressione qualquer tecla para continuar...");
                Console.ReadKey();
                Console.Clear();
            }

        } while (opcao != 0);
    }
}