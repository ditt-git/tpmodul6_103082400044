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
            this.id = id;
            this.title = title;
        }

        public void IncreasePlayCount(int playCount) 
        { 
            this.playCount = playCount;
        }

        public void PrintVideoDetails()
        {
            Console.WriteLine($"id Film : {id}");
            Console.WriteLine($"Judul Film : {title}");
            Console.WriteLine($"Film Count : {playCount}");
        }

        public static void Main (string[] args)
        {
            Random random = new Random();
            int idRandom = random.Next();

            SayaTubeVideo stv = new SayaTubeVideo(idRandom, "Konstruksi Film");
            stv.IncreasePlayCount(0);
            stv.PrintVideoDetails();
        }

    }

}
