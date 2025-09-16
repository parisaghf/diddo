using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox1.Text += 1.ToString();
            //به علاوه مساوی چون مقدار قبلس را نگه دارد
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }


        //TODO: 2 after rename add other events
        private void button11_Click(object sender, EventArgs e)
        {
            Button b = (Button)sender;
            textBox1.Text+= b.Text;
        }
    }
}
