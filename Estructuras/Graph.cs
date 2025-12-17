using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estructuras
{
    class Graph
    {
        // Adjacency matrix
        static int[,] matrix =
        {
            {0,1,1,0},
            {0,0,0,1},
            {0,0,0,1},
            {0,0,0,0}
        };

        public static string Show()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("Graph");
            sb.AppendLine("-----");

            sb.AppendLine("Adjacency List:");
            sb.AppendLine("1 -> 2, 3");
            sb.AppendLine("2 -> 4");
            sb.AppendLine("3 -> 4");
            sb.AppendLine("4 -> (no connections)");
            sb.AppendLine();

            sb.AppendLine("Adjacency Matrix:");
            sb.AppendLine("   1 2 3 4");

            for (int i = 0; i < 4; i++)
            {
                sb.Append((i + 1) + "  ");
                for (int j = 0; j < 4; j++)
                {
                    sb.Append(matrix[i, j] + " ");
                }
                sb.AppendLine();
            }

            return sb.ToString();
        }

        public static void Draw(Graphics g)
        {
            g.Clear(Color.White);

            Pen edge = new Pen(Color.Black, 2);
            Brush node = Brushes.LightBlue;

            Point n1 = new Point(80, 40);
            Point n2 = new Point(180, 100);
            Point n3 = new Point(80, 160);
            Point n4 = new Point(280, 130);

            g.DrawLine(edge, n1, n2);
            g.DrawLine(edge, n1, n3);
            g.DrawLine(edge, n2, n4);
            g.DrawLine(edge, n3, n4);

            DrawNode(g, node, n1, "1");
            DrawNode(g, node, n2, "2");
            DrawNode(g, node, n3, "3");
            DrawNode(g, node, n4, "4");
        }

        static void DrawNode(Graphics g, Brush b, Point p, string text)
        {
            g.FillEllipse(b, p.X - 15, p.Y - 15, 30, 30);
            g.DrawEllipse(Pens.Black, p.X - 15, p.Y - 15, 30, 30);
            g.DrawString(text, SystemFonts.DefaultFont, Brushes.Black, p.X - 5, p.Y - 7);
        }
    }
}
