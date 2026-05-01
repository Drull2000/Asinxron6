using System;
using System.Threading.Tasks;

namespace Asinxron6;
    class Program
    {
        static async Task Main()
        {
            Console.WriteLine("Начинаем приготовление завтрака\n");

           
            Task<Cofa> cofatask = NalivCofa();
            Task<Jaiko> jaikotask = JarimJaiko();
            Task<Bekon> bekontask = JarimHaram();
            Task<Tost> tosttask = DelaemTost();
            Task<Sok> soktask = NalivSok();

            
            await Task.WhenAll(cofatask, jaikotask, bekontask, tosttask, soktask);

            Console.WriteLine("\nЗавтрак готов!");
        }

        static async Task<Cofa> NalivCofa()
        {
            Console.WriteLine("Начали наливать кофе...");
            await Task.Delay(1000);
            Console.WriteLine("Кофе готово");
            return new Cofa();
        }

        static async Task<Jaiko> JarimJaiko()
        {
            Console.WriteLine("Начали готовить яйца");
            await Task.Delay(2000);
            Console.WriteLine("Яйца готовы");
            return new Jaiko();
        }

        static async Task<Bekon> JarimHaram()
        {
            Console.WriteLine("Начали готовить бекон");
            await Task.Delay(2500);
            Console.WriteLine("Бекон готов");
            return new Bekon();
        }

        static async Task<Tost> DelaemTost()
        {
            Console.WriteLine("Начали готовить тост");
            await Task.Delay(1500);

            Console.WriteLine("Наносим варенье");
            await Task.Delay(500);

            Console.WriteLine("Тост готов");
            return new Tost();
        }

        static async Task<Sok> NalivSok()
        {
            Console.WriteLine("Начали наливать сок");
            await Task.Delay(800);
            Console.WriteLine("Сок готов");
            return new Sok();
        }
    }

  
    class Cofa { }
    class Jaiko { }
    class Bekon { }
    class Tost { }
    class Sok { }