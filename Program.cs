using System;

class URI
{
    static void Main(string[] args)
    {
        // Lê quantidade de linhas e colunas
        string[] dados = Console.ReadLine().Split(' ');

        int N = int.Parse(dados[0]);
        int M = int.Parse(dados[1]);

        // Cria a matriz
        int[,] sabre = new int[N, M];

        int quantidadeSete = 0;

        // Preenche a matriz
        for (int i = 0; i < N; i++)
        {
            string[] valores = Console.ReadLine().Split(' ');

            for (int j = 0; j < M; j++)
            {
                sabre[i, j] = int.Parse(valores[j]);

                // Conta os valores 7
                if (sabre[i, j] == 7)
                {
                    quantidadeSete++;
                }
            }
        }

        int linhaSabre = 0;
        int colunaSabre = 0;

        bool encontrado = false;

        // Procura somente nas posições internas
        for (int i = 1; i < N - 1; i++)
        {
            for (int j = 1; j < M - 1; j++)
            {
                // Procura o centro do padrão
                if (sabre[i, j] == 42)
                {
                    // Movimentos para os 8 vizinhos
                    int[] dx = { -1, -1, -1, 0, 0, 1, 1, 1 };
                    int[] dy = { -1, 0, 1, -1, 1, -1, 0, 1 };

                    int contador = 0;

                    for (int k = 0; k < 8; k++)
                    {
                        int vizinhoLinha = i + dx[k];
                        int vizinhoColuna = j + dy[k];

                        if (sabre[vizinhoLinha, vizinhoColuna] == 7)
                        {
                            contador++;
                        }
                    }

                    if (contador == 8)
                    {
                        encontrado = true;

                        linhaSabre = i + 1;
                        colunaSabre = j + 1;
                    }
                }
            }
        }

        if (encontrado)
        {
            Console.WriteLine(linhaSabre + " " + colunaSabre);
        }
        else
        {
            Console.WriteLine("0 0");
        }

        // Quantidade total de valores 7
        Console.WriteLine(quantidadeSete);
    }
}