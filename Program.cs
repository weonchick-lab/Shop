using System;
using System.IO;
using System.Collections.Generic;

namespace Program
{
    class Program
    {
        static void Main()
        {
            int[] userMoneu = new int[2];

            System.Console.WriteLine("Ведіть суму покупки?");
            userMoneu[0] = int.Parse(Console.ReadLine());
            System.Console.WriteLine("Ведіть скільки грошей ви даєте?");
            userMoneu[1] = int.Parse(Console.ReadLine());

            Random znuzka = new Random();
            int kybuk = (int)znuzka.Next(0, 10);

            int math = Moneu(userMoneu, kybuk);

            if (userMoneu[1] > userMoneu[0] || kybuk == 1 || kybuk == 2 || kybuk == 3)
            {
                System.Console.WriteLine("Сьогодні знажка 10%");
                System.Console.WriteLine($"Ваша решта: {math}. Дякуємо за покупку!");
            }
            else if (userMoneu[1] == userMoneu[0] || kybuk == 4 || kybuk == 5 || kybuk == 6)
            {
                System.Console.WriteLine("Сьогодні  знажка 20%");
                System.Console.WriteLine("Дякуємо, без решти!");
            }
            else
            {
                System.Console.WriteLine($"Ей, не дури мене! Тобі не вистачає ще {math} грн!");
                System.Console.WriteLine("Ще й знажки не дам!");
            } 
        }

        public static int Moneu(int[] user, int kybuk)
        {
            if(kybuk == 1 || kybuk == 2 || kybuk == 3)
            {
                return user[1] - user[0] - 10;
            }
            else if(kybuk == 4 || kybuk == 5 || kybuk == 6)
            {
                return user[1] - user[0] - 20;
            }
            else
            {
                return user[1] - user[0];
            }
             
        }
    }
}