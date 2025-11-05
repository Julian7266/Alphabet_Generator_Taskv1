using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Alphabet_Generator_Task
{
    public partial class Form1 : Form
    {
        private Random random = new Random();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.Size = new System.Drawing.Size(1834, 1050);
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void btnAlphabet_Click(object sender, EventArgs e)
        {
            char ch = 'A';
            while (ch <= 'Z')
            {
                richTextBox1.AppendText(Convert.ToString(ch + "\t\t"));
                ch++;
            }

        }

        private void btnAlpha_Click(object sender, EventArgs e)
        {
            
            for (char ch = 'A'; ch <= 'Z'; ch++)
            {


                richTextBox1.SelectionColor = GetRandomColor();
                richTextBox1.AppendText("\t\t" + ch + "\t\t");
            }
        }

        private color GetRandomColor(object sender, EventArgs e)
        {
            int r = random.Next(256);
            int v = random.Next(256);
            int g = v;
            int b = random.Next(256);


            return Color.FromArgb(r, g, b);
        }
    }
}
