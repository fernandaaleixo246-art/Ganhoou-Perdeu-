using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Jogo_Ganhou_Perdeu
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            {
                Random random = new Random();

                int numeroSecreto = random.Next(1, 101);
                int limiteInferior = 1;
                int limiteSuperior = 100;

                int jogadorAtual = 1;
                int erros = 0;

                Console.WriteLine("=== JOGO ACERTOU: PERDEU! ===");

                while (true)
                {
                    Console.WriteLine();
                    Console.WriteLine($"Escolha um número entre {limiteInferior} e {limiteSuperior}");
                    Console.Write($"Jogador {jogadorAtual}: ");

                    int palpite;

                    if (!int.TryParse(Console.ReadLine(), out palpite) ||
                        palpite <= limiteInferior ||
                        palpite >= limiteSuperior)
                    {
                        erros++;

                        if (erros == 1)
                        {
                            Console.WriteLine("Palpite inválido. Verifique.");
                        }
                        else if (erros == 2)
                        {
                            Console.WriteLine("Palpite continua inválido. Preste atenção no intervalo.");
                        }
                        else
                        {
                            Console.WriteLine("Sem condição. Você não tem condição de continuar participando. Você perdeu!");

                            Console.WriteLine($"Jogador {jogadorAtual} perdeu!");
                            Console.WriteLine($"Jogador {(jogadorAtual == 1 ? 2 : 1)} venceu!");

                            break;
                        }

                        continue;
                    }

                    erros = 0;

                    if (palpite == numeroSecreto)
                    {
                        Console.WriteLine();
                        Console.WriteLine($"O número secreto era {numeroSecreto}.");
                        Console.WriteLine($"Jogador {jogadorAtual} acertou o número!");
                        Console.WriteLine("ACERTOU: PERDEU!");

                        Console.WriteLine($"Jogador {(jogadorAtual == 1 ? 2 : 1)} venceu!");

                        break;
                    }

                    if (palpite < numeroSecreto)
                    {
                        limiteInferior = palpite;
                    }
                    else
                    {
                        limiteSuperior = palpite;
                    }

                    if (jogadorAtual == 1)
                    {
                        jogadorAtual = 2;
                    }
                    else
                    {
                        jogadorAtual = 1;
                    }
                }

                Console.WriteLine("\nFim de jogo!");
                Console.ReadKey();
            }
        }
    }
    
}
