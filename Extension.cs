using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace DZ_Struct_Enum
{
    public static class NExtension
    {
        
        public static int CountWord(this string str)
        {
            char[] sw = { ' ', '!', ',', '.', '?','(',')','{','}','[',']' };
            string[] words = str.Split(sw, StringSplitOptions.RemoveEmptyEntries);
            return words.Length;
        }
        public static int LengthLastWord(this string str)
        {
            char[] sw = { ' ','!',',','.','?'};
            string[] words = str.Split(sw, StringSplitOptions.RemoveEmptyEntries);

            if (words.Length == 0) return 0;

            return words.Last().Length;
        }
        public static bool ValidStr(this string str)
        {
            Stack<char> stack = new Stack<char>();

            foreach (var ch in str)
            {
                if (ch == '(' || ch == '[' || ch == '{')
                    stack.Push(ch);

                else if (ch == ')' || ch == ']' || ch == '}')
                {
                    if (stack.Count == 0)
                        return false;

                    char open = stack.Pop();
                    if ((ch == ')' && open != '(') ||
                        (ch == ']' && open != '[') ||
                        (ch == '}' && open != '{'))
                        return false;
                }
            }

            return stack.Count == 0;
        }

        public static int[] Filter(this int[] numbs, Func<int,bool> pred)
        {
            List<int> res = new List<int>();

            foreach(var num in numbs)
            {
                if (pred(num))
                {
                    res.Add(num);
                }
            }
            return res.ToArray();
        }
    }


}

