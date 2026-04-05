using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tpmodul6_103082400044
{
    internal class SayaTubeVideo
    {
        private int id { get; }
        private String title { get; }
        private int playCount { get; set; }


        public SayaTubeVideo(int id, string title)
        {            
            if (string.IsNullOrWhiteSpace(title) || title.Length > 100)
            {
                throw new ArgumentException("Judul video tidak boleh null dan maksimal 100 karakter.");
            }

            this.id = id;
            this.title = title;
        }

        public void IncreasePlayCount(int playCount) 
        { 
            this.playCount = playCount;

            if (playCount > 10000000)
            {
                throw new ArgumentOutOfRangeException("PlayCount melebihi batas 10.000.000");
            }

            try
            {
                checked
                {
                    this.playCount += playCount;
                }
            }
            catch (OverflowException)
            {
                Console.WriteLine("Error: Terjadi overflow pada playCount! Jumlah sudah melebihi batas maksimal integer.");
            }
        }

        public void PrintVideoDetails()
        {
            Console.WriteLine($"id Film : {id}");
            Console.WriteLine($"Judul Film : {title}");
            Console.WriteLine($"Film Count : {playCount}");
            Console.WriteLine("");
        }

        public static void Main (string[] args)
        {
            Random random = new Random();
            int idRandom = random.Next();

            SayaTubeVideo stv = new SayaTubeVideo(idRandom, "Konstruksi Perangkat Lunak");

            //Exception PlayCount
            try
            {
                stv.IncreasePlayCount(11000000);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            stv.PrintVideoDetails();
        }

    }

}
