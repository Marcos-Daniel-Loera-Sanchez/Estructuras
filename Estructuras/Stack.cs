using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estructuras
{
    class Stack
    {
        public static string Show()
        {
            Stack<int> stack = new Stack<int>();
            stack.Push(10);
            stack.Push(20);
            stack.Push(30);

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Stack (LIFO):");
            sb.AppendLine("-------------");

            while (stack.Count > 0)
                sb.AppendLine(stack.Pop().ToString());
            
            return sb.ToString();
        }
    }
}
