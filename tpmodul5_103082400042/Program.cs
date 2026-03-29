using System;

namespace tpmodul5_103082400042
{
    public class HaloGeneric
    {
        public void SapaUser<T>(T name)
        {
            Console.WriteLine("Halo user " + name);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            HaloGeneric halo = new HaloGeneric();

            halo.SapaUser<string>("Andra");

            Console.WriteLine("\nTekan Enter untuk lanjut...");
            Console.ReadLine();
        }
    }
}