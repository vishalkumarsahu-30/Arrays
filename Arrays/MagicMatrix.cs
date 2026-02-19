namespace Arrays
{
    public class MagicMatrix
    {
        public static void show()
        {
            int n = 5;

            int[,] arr = new int[n, n];

            Console.WriteLine("Before:");
            for (int k = 0; k < n; k++)
            {
                for (int l = 0; l < n; l++)
                {
                    Console.Write(arr[k, l] + " ");
                }
                Console.WriteLine();
            }

            Console.WriteLine("\n");

            int i = n - 1;
            int j = n / 2;

            arr[i, j] = 1;

            for(int value = 2; value <= (n*n); value++)
            {
                if((i == (n-1) && j == 0))
                {
                    i--;
                }
                else if (j == 0)
                {
                    j = n - 1;
                    i++;
                }
                else if (i == (n-1))
                {
                    i = 0;
                    j--;
                }
                else
                {
                    i++;
                    j--;
                }
                if (arr[i,j] != 0)
                {
                    i--;
                    j++;
                    i--;
                }
                arr[i, j] = value;
            }

            Console.WriteLine("After: ");
            for(int k = 0; k < n; k++)
            {
                for(int l = 0; l < n; l++)
                {
                    Console.Write("{0,5:D}", arr[k, l]);
                }
                Console.WriteLine();
            }
        }
    }
}
