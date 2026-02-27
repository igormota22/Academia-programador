namespace Teste_2___Corrida
{
    internal class Corrida
    {
        int[] pista;
        int jogador1 = 0, jogador2 = 0;
        private Random random;


        public void IniciarCorrida()
        {
            pista = new int[30];
            random = new Random();

            while (jogador1 < pista.Length - 1 || jogador2 < pista.Length - 1)
            {


                Console.WriteLine("Jogador 1,pressione 'Enter' para rolar o dado");
                Console.ReadKey();


                int dado1 = random.Next(1, 7);
                Console.WriteLine($"O número sorteado foi {dado1}");

                jogador1 = Math.Min(jogador1 + dado1, pista.Length - 1);
                int posicaoAnterior1 = jogador1;
                Console.WriteLine($"Jogador 1 está na posição {jogador1}");


                VerificarEvento(1, ref jogador1);
                Console.ReadKey();


                if (jogador1 == pista.Length - 1)
                {
                    Console.WriteLine("Jogador 1 venceu");
                    return;
                }



                Console.WriteLine("Jogador 2 está rolando o dado");
                int dado2 = random.Next(1, 7);
                Console.WriteLine($"O número sorteado foi {dado2}");

                int posicaoAnterior2 = jogador2;
                jogador2 = Math.Min(jogador2 + dado2, pista.Length - 1);
                Console.WriteLine($"Jogador 2 está na posição {jogador2}");


                VerificarEvento(2, ref jogador2);


                if (jogador2 == pista.Length - 1)
                {
                    Console.WriteLine("Jogador 2 venceu");
                    return;
                }
            }
        }

        private void VerificarEvento(int jogador, ref int posicao)

        {
            if (posicao == 5)
            {
                posicao += 1;
                Console.WriteLine($"jogador{jogador} avançou mais 1 posição");
                Console.WriteLine($"O jogador{jogador} está na posição {posicao}");

            }
            else if (posicao == 15)
            {
                posicao += 2;
                Console.WriteLine($"jogador{jogador} avançou mais 2 posições");
                Console.WriteLine($"O jogador{jogador} está na posição {posicao}");
            }
            else if (posicao == 25)
            {
                posicao += 3;
                Console.WriteLine($"jogador{jogador} avançou mais 3 posições");
                Console.WriteLine($"O jogador{jogador} está na posição {posicao}");
            }
            else if (posicao == 10)
            {
                posicao -= 1;
                Console.WriteLine($"jogador{jogador} retrocedeu menos 1 posição");
                Console.WriteLine($"O jogador{jogador} está na posição {posicao}");
            }
            else if (posicao == 20)
            {
                posicao -= 2;
                Console.WriteLine($"jogador{jogador} retrocedeu menos 2 posições");
                Console.WriteLine($"O jogador{jogador} está na posição {posicao}");
            }

            else
            {
                Console.WriteLine("Não houve nenhum evento");

            }
        }
    }
}

