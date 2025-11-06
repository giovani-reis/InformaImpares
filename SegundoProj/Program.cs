using System.Runtime.Serialization;

namespace SegundoProj
{
    internal class Program
    {



        static void Main(string[] args)
        {
            int[] MostraImpar(int num)
            {
                int vez = 1;
                int tamanho = (num / 2);
                int[] result = new int[tamanho];

                if (num < 2)
                {
                    result[0] = num;
                    return result;
                }
                for (int i = 0; vez < num; i++)
                {
                    result[i] = vez;
                    vez = vez + 2;
                }
                return result;
                
            }

            int decisao;
            do
            {

                int num;
                Console.Clear();
                Console.Write("Bem vindo. Nesse programa, você informa um número e " +
                                    "diremos todos os ímpares que estão abaixo dele!\n\n");

                Console.Write("Escreva um número inteiro: ");
                while (true)
                {
                    try
                    {

                        num = int.Parse(Console.ReadLine());

                        if (num < 0)
                        {
                            Console.Clear();
                            Console.Write("Apenas números positivos: ");
                            continue;
                        }
                        break;
                    }

                    catch
                    {
                        Console.Clear();
                        Console.Write("Entrada inválida. Digite novamente: ");
                    }

                }
                int tamanho = (num / 2) + 1;
                int[] result = new int[tamanho];
                if (num < 2)
                {
                    Console.WriteLine("Nenhum número impar abaixo!\n");

                }
                else
                {
                    result = MostraImpar(num);

                    Console.Write("Números ímpares:\n");
                    for (int i = 0; i < result.Length; i++)
                    {
                        Console.WriteLine(result[i]);

                    }
                }
                Console.WriteLine("Digite [0] para ENCERRAR o programa,\n"+
                                 "ou qualquer tecla para continuar...");

                try
                {

                    decisao = int.Parse(Console.ReadLine());
                }
                catch
                {
                    decisao = 1;
                }

            } while (decisao != 0);

        }
    }
}