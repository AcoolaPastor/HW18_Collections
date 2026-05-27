using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace HW18_Collections
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите строку:");
            string str = Console.ReadLine();
            Console.WriteLine(Check(str) ? "Скобки расставлены корректно" : "Скобки расставлены НЕ корректно");
        }

        static bool Check(string str)
        {
            Stack<char> stack = new Stack<char>();

            Dictionary<char, char> sk = new Dictionary<char, char>()
        {
            { '(', ')' },
            { '[', ']' },
            { '{', '}' }
        };

            foreach (char c in str)
            {
                if (sk.ContainsKey(c))
                {
                    stack.Push(sk[c]);
                }

                else if (sk.ContainsValue(c))
                {
                    if (stack.Count == 0 || stack.Pop() != c)
                    {
                        return false;
                    }
                }
            }
            //if (stack.Count == 0)
            //    return true;
            //else 
            //    return false;
            return stack.Count == 0;
        }
    }
}
