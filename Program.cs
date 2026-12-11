using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace cshomework10
{
    class Student
    {
        public string Name;
        public string Group;

        public Student(string name, string group)
        {
            Name = name;
            Group = group;
        }

        public string Line
        {
            get { return Name + ";" + Group; }
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            
            List<Student> students = ReadStudents("students.txt");
            List<string> groups = students.Select(s => s.Group).Distinct().ToList();
            if (groups.Count < 2)
            {
                Console.WriteLine("Нужно минимум две группы. Розыгрыш не проводится.");
                return;
            }

            Console.Write("Название мероприятия: ");
            string title = Console.ReadLine();
            Console.Write("Дата (дд.мм.гггг): ");
            string date = Console.ReadLine();
            Console.Write("Сколько человек нужно от каждой группы: ");
            int count = int.Parse(Console.ReadLine());
            Console.Write("Желающие участвовать (Фамилия Имя через запятую, Enter - никто): ");
            HashSet<string> volunteers = ReadVolunteers(Console.ReadLine());

            HashSet<string> recent = ReadRecentParticipants("events.txt", 3);
            Random random = new Random();
            List<Student> chosen = new List<Student>();

            foreach (string group in groups)
            {
                List<Student> members = students.Where(s => s.Group == group).ToList();
                chosen.AddRange(ChooseFromGroup(members, count, volunteers, recent, random));
            }

            File.AppendAllText("events.txt", "# " + date + ";" + title + Environment.NewLine);
            File.AppendAllLines("events.txt", chosen.Select(s => s.Line));

            Console.WriteLine();
            Console.WriteLine("Выбраны участники мероприятия \"" + title + "\" на " + date + ":");
            foreach (Student s in chosen)
            {
                Console.WriteLine(s.Name + " (" + s.Group + ")");
            }
            Console.WriteLine("Результат записан в файл events.txt");
        }

        static List<Student> ReadStudents(string path)
        {
            List<Student> list = new List<Student>();
            foreach (string line in File.ReadAllLines(path))
            {
                string[] parts = line.Split(';');
                if (parts.Length == 2)
                {
                    list.Add(new Student(parts[0].Trim(), parts[1].Trim()));
                }
            }
            return list;
        }

        static HashSet<string> ReadVolunteers(string text)
        {
            HashSet<string> volunteers = new HashSet<string>();
            if (text == null)
            {
                return volunteers;
            }
            foreach (string name in text.Split(','))
            {
                if (name.Trim() != "")
                {
                    volunteers.Add(name.Trim());
                }
            }
            return volunteers;
        }

        static HashSet<string> ReadRecentParticipants(string path, int eventsCount)
        {
            List<List<string>> events = new List<List<string>>();
            if (File.Exists(path))
            {
                foreach (string line in File.ReadAllLines(path))
                {
                    if (line.StartsWith("#"))
                    {
                        events.Add(new List<string>());
                    }
                    else if (line.Trim() != "" && events.Count > 0)
                    {
                        events[events.Count - 1].Add(line.Trim());
                    }
                }
            }

            HashSet<string> recent = new HashSet<string>();
            foreach (List<string> e in events.Skip(Math.Max(0, events.Count - eventsCount)))
            {
                foreach (string line in e)
                {
                    recent.Add(line);
                }
            }
            return recent;
        }

        static List<Student> ChooseFromGroup(List<Student> group, int count, HashSet<string> volunteers, HashSet<string> recent, Random random)
        {
            List<Student> chosen = new List<Student>();
            List<Student> pool = new List<Student>();

            foreach (Student s in group)
            {
                if (volunteers.Contains(s.Name) && chosen.Count < count)
                {
                    chosen.Add(s);
                }
                else
                {
                    pool.Add(s);
                }
            }

            while (chosen.Count < count && pool.Count > 0)
            {
                int total = 0;
                foreach (Student s in pool)
                {
                    total += Weight(s, recent);
                }

                int r = random.Next(total);
                foreach (Student s in pool)
                {
                    r -= Weight(s, recent);
                    if (r < 0)
                    {
                        chosen.Add(s);
                        pool.Remove(s);
                        break;
                    }
                }
            }
            return chosen;
        }

        static int Weight(Student s, HashSet<string> recent)
        {
            if (recent.Contains(s.Line))
            {
                return 1;
            }
            return 3;
        }
    }

}
