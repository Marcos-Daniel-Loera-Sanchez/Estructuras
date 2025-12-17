using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TreeView;

namespace Estructuras
{
    public partial class Form1 : Form
    {
        bool showGraph = false;
        public Form1()
        {
            InitializeComponent();
            LoadMenu();
        }

        void LoadMenu()
        {
            cmbStructures.Items.AddRange(new object[]
            {
                "Simple List",
                "Double List",
                "Circular Double List",
                "Stack",
                "Queue",
                "Binary Tree",
                "Graph",
                "Dictionary",
                "Hash Table"
            });
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            txtResult.Clear();
            showGraph = false;
            picGraph.Visible = true;
            picGraph.Invalidate(); // limpia

            switch (cmbStructures.SelectedIndex)
            {
                case 6: // Graph
                    txtResult.Text = Graph.Show();
                    showGraph = true;
                    picGraph.Visible = true;
                    picGraph.Invalidate(); // fuerza repintado
                    break;

                case 0: txtResult.Text = SimpleList.Show(); break;
                case 1: txtResult.Text = DoubleList.Show(); break;
                case 2: txtResult.Text = CircularDoubleList.Show(); break;
                case 3: txtResult.Text = Stack.Show(); break;
                case 4: txtResult.Text = Queue.Show(); break;
                case 5: txtResult.Text = BinaryTrees.Show(); break;
                case 7: txtResult.Text = Dictionary.Show(); break;
                case 8: txtResult.Text = HashTable.Show(); break;
            }
        }
    

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void picGraph_Click(object sender, EventArgs e)
        {

        }

        private void picGraph_Paint(object sender, PaintEventArgs e)
        {
            if (showGraph)
            {
                Graph.Draw(e.Graphics);
            }
        }
    }
}
