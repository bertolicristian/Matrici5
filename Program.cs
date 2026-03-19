namespace Matrici5
{
    internal class Program
    {
        static void Somma(int[,] M1, int[,] M2)
        {
            for (int i = 0; i < M1.GetLength(0); i++)
            {
                for (int j = 0; j < M1.GetLength(1); j++)
                {
                    for (int k = 0; k < M2.GetLength(0); k++)
                    {
                        for (int l = 0; l < M2.GetLength(1); l++)
                        {
                            if (k != i && l != j)
                            {
                                M2[i,j] += M1[k,l];
                            }
                        }
                    }
                }
            }

            for (int i = 0;i < M2.GetLength(0);i++)
            {
                Console.WriteLine();
                for (int j = 0;j < M2.GetLength(1);j++)
                {
                    Console.Write(M2[i, j] + " ");

                }
            }
        }

        static void Somma2(int[,] M1, int[,] M2)
        {
            int[] vC = new int[M1.GetLength(0)];
            int[] vR = new int[M1.GetLength(0)];
            int s = 0;

            for (int i = 0; i < M1.GetLength(0); i++)
            {
                for (int j = 0; j < M1.GetLength(1); j++)
                {
                    vR[i] += M1[i, j];

                    s = s + M1[i, j];
                }
            }

            for (int i = 0; i < M1.GetLength(1); i++)
            {
                for (int j = 0; j < M1.GetLength(0); j++)
                {
                    vC[i] += M1[j,i];
                }
            }

            for (int i = 0; i < vC.Length; i++)
            {
                Console.Write(vC[i] + " ");
            }

            Console.WriteLine();

            for (int i = 0;i < vR.Length; i++)
            {
                Console.Write(vR[i] + " ");
            }

            Console.WriteLine();
            Console.WriteLine();

            for (int i = 0; i < M1.GetLength (0); i++)
            {
                Console.WriteLine();
                for (int j = 0;j < M1.GetLength(1); j++)
                {
                    M2[i,j] = s - vR[i] - vC[j] + M1[i,j];

                    Console.Write(M2[i,j] + " ");
                }
            }
        }

        static void Main(string[] args)
        {
            int[,] M1 =
{
    { 2, 1, 1, 3 },
    { 1, 4, 1, 1 },
    { 1, 1, 1, 2 },
    { 1, 3, 1, 1 }
};
            int[,] M2 = new int[M1.GetLength(0), M1.GetLength(1)];

            Somma(M1, M2);

            Console.WriteLine();
            Console.WriteLine();

            Somma2(M1, M2);

        } 
    }
}
