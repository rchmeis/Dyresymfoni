using System.Media;

namespace Dyresymfoni
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Velkommen til Dyresomfonien!");
            Console.WriteLine("Lyt til lyden og gæt hvilket dyr der laver den!");

            Random random = new Random();
            int animal = random.Next(1, 7);
            string animalStr = "";
                        

            switch (animal)
            {
                case 1:
                    animalStr = "abe";
                    break;
                case 2:
                    animalStr = "ko";
                    break;
                case 3:
                    animalStr = "hest";
                    break;
                case 4:
                    animalStr = "hund";
                    break;
                case 5:
                    animalStr = "fugl";
                    break;
                case 6:
                    animalStr = "kat";
                    break;
                default:
                    break;
            }
            //random comment for git 
           
            /*SoundPlayer player = new SoundPlayer();
            player.Soundlocation = "@C:\Users\Admin\Desktop\Programmering\Dyresymfoni\mixkit-cartoon-monkey-mocking-and-giggling-108.wav";
            player.Play();*/

            Console.WriteLine("Hvilket dyr lavede lyden?");
            String guess = Console.ReadLine().ToLower();

            if(guess== animalStr)
            { Console.WriteLine($"Korrekt! Det var en {guess}!"); }
            else {
                while(guess!=animalStr)
                {
                    Console.WriteLine("Ups, du gættede forkert - prøv igen!");
                    guess = Console.ReadLine().ToLower();

 }
            }
        }
    }
}
