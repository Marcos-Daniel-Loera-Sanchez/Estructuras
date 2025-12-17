using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estructuras
{
    class Queue
    {
        public static string Show()
        {
            Queue<int> queue = new Queue<int>();
            queue.Enqueue(1);
            queue.Enqueue(2);
            queue.Enqueue(3);

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Queue (FIFO):");
            sb.AppendLine("-------------");

            while (queue.Count > 0)
                sb.AppendLine(queue.Dequeue().ToString());
            
            return sb.ToString();
        }
    }
}
