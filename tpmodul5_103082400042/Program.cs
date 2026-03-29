using System;

namespace tpmodul5_103082400042
{
    public class HaloGeneric {
        public void SapaUser<T>(T name) {
            Console.WriteLine("Halo user " + name);
        }
    }
     public class DataGeneric<T>{
            private T data;
            public DataGeneric(T data) {
                this.data = data;
            }

            public void PrintData() {
                Console.WriteLine("Data yang tersimpan adalah: " + this.data); 
            }
     }
    class Program {
        static void Main(string[] args) {
            // Buat panggil HaloGeneric
            HaloGeneric halo = new HaloGeneric();
            halo.SapaUser<string>("Andra");

            // Buat panggil DataGeneric
            DataGeneric<string> dataNIM = new DataGeneric<string>("103082400042");
            dataNIM.PrintData();

            Console.WriteLine("\nTekan Enter untuk lanjut...");
            Console.ReadLine();
        }
    }   
}