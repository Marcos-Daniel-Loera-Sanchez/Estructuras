using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estructuras
{
    class CircularDoubleList
    {
        public static string Show()
        {
            Node n1 = new Node(5);
            Node n2 = new Node(10);
            Node n3 = new Node(15);

            n1.Next = n2;
            n2.Prev = n1;
            n2.Next = n3;
            n3.Prev = n2;

            n3.Next = n1;
            n1.Prev = n3;

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Circular Double List:");
            sb.AppendLine("----------------------------"); 

            Node current = n1;
            for (int i = 0; i < 3; i++)
            {
                sb.Append(current.Value + " <-> ");
                current = current.Next;
            }

            sb.Append("back to start");
            return sb.ToString();
        }
    }
}
