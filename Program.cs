using System.ComponentModel.DataAnnotations;

namespace Project18_DZ
{
    internal class Program
    {
        static void PrintHeader(string text, int totalWidth = 50)
        {
            int padding = totalWidth - text.Length - 2;

            if (padding <= 0)
            {
                Console.WriteLine(text);
                return;
            }

            string dashes = new string('-', padding / 2);
            string extraDash = (padding % 2 == 0) ? "" : "-";

            Console.WriteLine($"\n\n{dashes} {text} {dashes}{extraDash}\n");
        }

        static void Main(string[] args)
        {



            PrintHeader("Ex1");
            int[] arr1 = { -5, -1, 2, 31, -4, -2, 2, 7, 10, 3 };
            
            foreach (var item in arr1)
            {
                Console.Write(item + " ");
            }
            var arr1_1 = from i in arr1
                         where i > 0
                         orderby i
                         select i;

            PrintHeader("Ex1 Result");
            foreach (var item in arr1_1)
            {
                Console.Write(item + " ");
            }

            PrintHeader("Ex1 Method Result");
            var arr1_2 = arr1.Where(i => i > 0).Order();
            foreach (var item in arr1_2)
            {
                Console.Write(item + " ");
            }

            ////////////////////////////////////////////////////////////////////////////////////////////

            PrintHeader("Ex2");
            int[] arr2 = { -5, -1, 2, 31, -4, -2, 2, 7, 10, 3 };
            foreach (var item in arr2)
            {
                Console.Write(item + " ");
            }
            var arr2_1 = from i in arr2
                         where i >= 10 && i < 100
                         select i;

            PrintHeader("Ex2 Result");
            foreach (var item in arr2_1)
            {
                Console.Write(item + " ");
            }
            Console.WriteLine($"\nAverage :: {arr2_1.Average()}");

            PrintHeader("Ex2 Method Result");
            var arr2_2 = arr2.Where(i => i >= 10 && i < 100);
            foreach (var item in arr2_2)
            {
                Console.Write(item + " ");
            }
            Console.WriteLine($"\nAverage :: {arr2_2.Average()}");

            ////////////////////////////////////////////////////////////////////////////////////////////

            PrintHeader("Ex3");
            List<int> years = new List<int> { 2020, 2021, 2024, 2025, 2026, 1998, 2000, 2012 };
            foreach (var item in years)
            {
                Console.Write(item + " ");
            }
            var years2 = from i in years
                         where (i % 4 == 0 && i % 100 != 0) || (i % 400 == 0)
                         orderby i
                         select i;

            PrintHeader("Ex3 Result");
            foreach (var item in years2)
            {
                Console.Write(item + " ");
            }

            PrintHeader("Ex3 Method Result");
            var years3 = years.Where(i => (i % 4 == 0 && i % 100 != 0) || (i % 400 == 0)).Order();

            foreach (var item in years3)
            {
                Console.Write(item + " ");
            }

            ////////////////////////////////////////////////////////////////////////////////////////////

            PrintHeader("Ex4");
            int[] arr4 = { -5, -1, 2, 31, -4, -2, 2, 7, 10, 3 };

            foreach (var item in arr4)
            {
                Console.Write(item + " ");
            }
            var arr4_1 = from i in arr4
                         where i % 2 == 0
                         select i;

            PrintHeader("Ex4 Result");
            foreach (var item in arr4_1)
            {
                Console.Write(item + " ");
            }
            Console.WriteLine($"\nMax :: {arr4_1.Max()}");

            var arr4_2 = arr4.Where(i =>i%2 == 0);
            PrintHeader("Ex4 Method Result");
            foreach (var item in arr4_2)
            {
                Console.Write(item + " ");
            }
            Console.WriteLine($"\nMax :: {arr4_2.Max()}");

            ////////////////////////////////////////////////////////////////////////////////////////////


            PrintHeader("Ex5");
            List<string> list1 = new List<string> { "Yellow", "Magenta", "White", "Blue" };

            foreach (var item in list1)
            {
                Console.Write(item + " ");
            }
            var list1_1 = from i in list1
                         select i + "!!!";

            PrintHeader("Ex5 Result");
            foreach (var item in list1_1)
            {
                Console.Write(item + " ");
            }

            var list1_2 = list1.Select(i => i+"!!!");
            PrintHeader("Ex5 Method Result");
            foreach (var item in list1_2)
            {
                Console.Write(item + " ");
            }
            ////////////////////////////////////////////////////////////////////////////////////////////

            PrintHeader("Ex6");
            List<string> list2 = new List<string> { "Yellow?", "Magenta", "White", "Blue?" };
            char ch = '?';
            foreach (var item in list2)
            {
                Console.Write(item + " ");
            }
            var list2_1 = from i in list2
                          where i.Contains(ch)
                          select i;

            PrintHeader("Ex6 Result");
            foreach (var item in list2_1)
            {
                Console.Write(item + " ");
            }

            var list2_2 = list2.Where(i => i.Contains(ch));
            PrintHeader("Ex6 Method Result");
            foreach (var item in list2_2)
            {
                Console.Write(item + " ");
            }
            ////////////////////////////////////////////////////////////////////////////////////////////


            PrintHeader("Ex7");
            List<string> list3 = new List<string> { "Yellow", "Magenta", "White", "Blue", "Aellow", "Redd" };
            foreach (var item in list3)
            {
                Console.Write(item + " ");
            }

            IEnumerable<IGrouping<int, string>> list3_1 = from i in list3
                                                          group i by i.Length;


            PrintHeader("Ex7 Result");
            foreach (IGrouping<int, string> item in list3_1)
            {
                Console.Write($"Key : {item.Key}. Value : ");
                foreach (var el in item)
                {
                    Console.Write(el + " ");
                }
                Console.WriteLine();
            }

            IEnumerable<IGrouping<int, string>> list3_2 = list3.GroupBy(i => i.Length);
            PrintHeader("Ex7 Method Result");
            foreach (IGrouping<int, string> item in list3_2)
            {
                Console.Write($"Key : {item.Key}. Value : ");
                foreach (var el in item)
                {
                    Console.Write(el + " ");
                }
                Console.WriteLine();
            }
        }
    }
}
