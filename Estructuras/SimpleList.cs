using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estructuras
{
    class SimpleList
    {
        public static string Show()
        {
            Node head = new Node(10);
            head.Next = new Node(20);
            head.Next.Next = new Node(30);

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Simple List:");
            sb.AppendLine("-------------------");

            Node current = head;
            while (current != null)
            {
                sb.Append(current.Value + " -> ");
                current = current.Next;
            }
            sb.Append("null");
            return sb.ToString();
        }
    }
}
