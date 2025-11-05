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
    }
}
