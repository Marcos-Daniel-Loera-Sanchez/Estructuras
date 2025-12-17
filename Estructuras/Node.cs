using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estructuras
{
    class Node
    {
        public int Value;
        public Node Next;
        public Node Prev;
        public Node Left;
        public Node Right;

        public Node(int value)
        {
            Value = value;
            Next = null;
            Prev = null;
            Left = null;
            Right = null;
        }
    }
}
