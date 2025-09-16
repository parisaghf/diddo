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
    public partial class frmSimpleCalc : Form
    {

        int firstNumber = 0;
        int secondNumber = 0;
        int resultNumber = 0;
        public frmSimpleCalc()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            //
            firstNumber = Convert.ToInt32(txtNum1.Text);
            secondNumber = Convert.ToInt32(txtNum2.Text);
          
            //
            resultNumber = firstNumber + secondNumber;
           
            //
            txtResult.Text = resultNumber.ToString();
        }

        private void btnDiff_Click(object sender, EventArgs e)
        {
            //
            firstNumber = Convert.ToInt32(txtNum1.Text);
            secondNumber = Convert.ToInt32(txtNum2.Text);

            //
            if (firstNumber > secondNumber)
                resultNumber = firstNumber - secondNumber;
            else
                resultNumber = secondNumber - firstNumber;

            //
            txtResult.Text = resultNumber.ToString();

        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            firstNumber = 0;
            secondNumber = 0;
            resultNumber = 0;

            txtNum1.Text = string.Empty;
            txtNum2.Text = string.Empty;
            txtResult.Text = string.Empty;
        }
    }
}
