using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Course2lab7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[,] G;
            int numG, current;
            int[] visited;
            Random rand = new Random();

            Console.WriteLine("Введите количество вершин в графе: ");
            numG = Convert.ToInt32(Console.ReadLine());

            visited = new int[numG];
            G = new int[numG, numG];

            for(int i = 0; i < numG; i++)
            {
                visited[i] = 0;
                for(int j = i; j < numG; j++)
                {
                    G[i, j] = G[j,i] = (i == j ? 0 : rand.Next(0, 2));
                }
            }

            Console.WriteLine("\nСгенерированная матрица:");
            for(int i = 0; i < numG; i++)
            {
                for(int j = 0; j < numG; j++)
                {
                    Console.Write(G[i,j] + " ");
                }
                Console.WriteLine();
            }

            Console.WriteLine("Выберите, с какой вершины осуществлять обход графа в глубину: ");
            current = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Путь обхода графов: ");
            Program.DFS(G, numG, visited, current);
        }

        public static void DFS(int[,] G, int numG, int[] visited, int s)
        {
            visited[s] = 1;
            Console.Write(s + " ");

            for(int i = 0; i < numG; i++)
            {
                if (G[s,i] == 1 && visited[i] == 0)
                {
                    DFS(G, numG, visited, i);
                }
            }
        }
    }
}
