using System.Security.Cryptography;

namespace es_array_classe11_11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numeri = {1,2,3,3,5};       
            int[] numeri1 = {6,7,8,9,10};
            int[] r;
            r = new int[numeri.Length+numeri1.Length];
            
            for (int i = 0;i < numeri.Length;i++) {

                r[i] = numeri[i];
            }
            for (int i = numeri.Length;i < r.Length ; i++)
            {
                r[i] = numeri1[i-numeri.Length];
            }
            for (int i = 0; i < r.Length; i++)
            {
                Console.WriteLine(r[i]);
            }
     
            
        }
    }
}
