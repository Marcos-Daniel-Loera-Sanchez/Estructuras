using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estructuras
{
    class DoubleList
    {
        public static string Show()
        {
            Node n1 = new Node(1);
            Node n2 = new Node(2);
            Node n3 = new Node(3);

            n1.Next = n2;
            n2.Prev = n1;
            n2.Next = n3;
            n3.Prev = n2;

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Double List:");
            sb.AppendLine("-------------------");

            Node current = n1;
            while (current != null)
            {
                sb.Append(current.Value + " <-> ");
                current = current.Next;
            }

            sb.Append("null");
            return sb.ToString();
        }
    }
}
