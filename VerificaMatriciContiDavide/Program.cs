namespace VerificaMatriciContiDavide
{
    internal class Program
    {
        static bool Verifica(int[,] M)
        {
            int[] vetI = new int[M.GetLength(1)];
            int[] vetF = new int[M.GetLength(1)];

            int cont = 0;

            
            for (int j = 0; j < M.GetLength(1); j++)
            {
                vetI[j] = M[0, j];
            }

            for (int i = 1; i < M.GetLength(0); i++)
            {
                for (int j = 0; j < M.GetLength(1); j++)
                {
                    vetF[j] = M[i, j];
                }

                if (vetI == vetF)
                {
                    cont = cont + 1;
                }
            }

            if(cont == 0)
            {
                return false;
            }
            else
            {
                return true;
            }

        }

        static void Trova(int[,] M, int x, int y)
        {
            int x1 = 0, y1 = 0;

            if (M[x, y] == 1)
            {
                Console.WriteLine("Trovato");
            }
            else
            {
                for(int i = 0; i < M.GetLength(0); i++)
                {
                    for(int j = 0; j < M.GetLength(1); j++)
                    {
                        if(M[i, j] == 1)
                        {
                            x1 = i;
                            y1 = j;
                        }
                    }
                }

                if (x < x1)
                {
                    Console.WriteLine("Più in basso");
                }
                else if(x > x1)
                {
                    Console.WriteLine("Più in alto");
                }
                else if(x==x1 && y != y1)
                {
                    Console.WriteLine("Stessa riga");
                }
            }
        }

        static int Pattern(char[,] M, int x)
        {
            int y = 0;

            for(int i=0; i<M.GetLength(0); i++)
            {
                for (int j = 0; j < M.GetLength(1); j++)
                {
                    if (M[x, j] == M[i, j])
                    {
                        y = j;
                    }
                }
            }

            return y;
        }

        static void Main(string[] args)
        {
            //Es1 
            int[,] M = { { 0, 1, 1, 1 }, { 1, 1, 0, 0 }, { 1, 1, 1, 1 }, { 0, 1, 1, 1 } };

            Console.WriteLine(Verifica(M));

            //Es2
            int[,] M2 = { { 0, 0, 1 }, { 0, 0, 0 }, { 0, 0, 0 } };
            int x, y;

            Console.Write("Inserisci x: ");
            x = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine();

            Console.Write("Inserisci y: ");
            y = Convert.ToInt32(Console.ReadLine());

            Trova(M2, x, y);

            //Es3
            char[,] M3 = { { 'm', 'u', 't', 'u', 's' }, { 'd', 'e', 'd', 'i', 't' }, { 'n', 'o', 'm', 'e', 'n' }, { 'c', 'o', 'c', 'i', 's' } };

            Console.Write("Inserisci x: ");
            x = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine(Pattern(M3, x));
        }
    }
}
