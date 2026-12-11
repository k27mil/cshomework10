using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cshomework10
{
    delegate void HobbyEventHandler(string eventName);

    class EventSource
    {
        public event HobbyEventHandler EventHappened;

        public void Announce(string eventName)
        {
            if (EventHappened != null)
            {
                EventHappened(eventName);
            }
        }
    }

    class Person
    {
        private string name;
        private string hobbyEvent;
        private string reaction;

        public Person(string name, string hobbyEvent, string reaction)
        {
            this.name = name;
            this.hobbyEvent = hobbyEvent;
            this.reaction = reaction;
        }

        public void OnEvent(string eventName)
        {
            if (eventName == hobbyEvent)
            {
                Console.WriteLine(name + ": " + reaction);
            }
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            
            string[] events = { "Выход сериала", "Концерт", "Футбольный матч" };

            EventSource source = new EventSource();
            Person anna = new Person("Анна", "Выход сериала", "Ура! Вечером смотрю новую серию!");
            Person boris = new Person("Борис", "Концерт", "Бегу покупать билеты!");
            Person vika = new Person("Вика", "Футбольный матч", "Зову друзей смотреть матч!");

            source.EventHappened += anna.OnEvent;
            source.EventHappened += boris.OnEvent;
            source.EventHappened += vika.OnEvent;

            for (int i = 0; i < events.Length; i++)
            {
                Console.WriteLine((i + 1) + ". " + events[i]);
            }
            Console.Write("Номер события: ");
            int number = int.Parse(Console.ReadLine());

            if (number < 1 || number > events.Length)
            {
                Console.WriteLine("Такого события нет.");
                return;
            }
            source.Announce(events[number - 1]);
        }
    }

}
