using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estructuras
{
    class BinaryTrees
    {
        private Node root;

        public BinaryTrees()
        {
            // Example tree
            root = new Node(10);
            root.Left = new Node(5);
            root.Right = new Node(15);
            root.Left.Left = new Node(3);
            root.Left.Right = new Node(7);
            root.Right.Right = new Node(18);
        }

        // 🔹 ESTE MÉTODO ES EL QUE LLAMA TU SWITCH
        public static string Show()
        {
            BinaryTrees tree = new BinaryTrees();
            return tree.ShowAllOrders();
        }

        // 🔹 AQUÍ SE MUESTRAN TODOS LOS RECORRIDOS
        private string ShowAllOrders()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("Binary Tree Traversals");
            sb.AppendLine("----------------------");

            sb.Append("InOrder: ");
            InOrder(root, sb);
            sb.AppendLine();

            sb.Append("PreOrder: ");
            PreOrder(root, sb);
            sb.AppendLine();

            sb.Append("PostOrder: ");
            PostOrder(root, sb);
            sb.AppendLine();

            sb.Append("LevelOrder: ");
            LevelOrder(sb);

            return sb.ToString();
        }

        // -------- TRAVERSALS --------

        private void InOrder(Node node, StringBuilder sb)
        {
            if (node == null) return;
            InOrder(node.Left, sb);
            sb.Append(node.Value + " ");
            InOrder(node.Right, sb);
        }

        private void PreOrder(Node node, StringBuilder sb)
        {
            if (node == null) return;
            sb.Append(node.Value + " ");
            PreOrder(node.Left, sb);
            PreOrder(node.Right, sb);
        }

        private void PostOrder(Node node, StringBuilder sb)
        {
            if (node == null) return;
            PostOrder(node.Left, sb);
            PostOrder(node.Right, sb);
            sb.Append(node.Value + " ");
        }

        private void LevelOrder(StringBuilder sb)
        {
            if (root == null) return;

            Queue<Node> queue = new Queue<Node>();
            queue.Enqueue(root);

            while (queue.Count > 0)
            {
                Node current = queue.Dequeue();
                sb.Append(current.Value + " ");

                if (current.Left != null)
                    queue.Enqueue(current.Left);
                if (current.Right != null)
                    queue.Enqueue(current.Right);
            }
        }
    }
}
