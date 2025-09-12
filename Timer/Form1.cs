using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Timer
{
    public partial class Form1 : Form
    {
        EnmWorkType? workType = null;
        bool isBusy;
        DateTime stratDT = new DateTime();
        DateTime endDT = new DateTime();
        double diffMinutes = 0;
        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void btnBilling_Click(object sender, EventArgs e)
        {
            Do(EnmWorkType.Billing);
        }
        private void btnFD_Click(object sender, EventArgs e)
        {
            Do(EnmWorkType.FD);

        }
        private void btnCall_Click(object sender, EventArgs e)
        {
            Do(EnmWorkType.Call);

        }
        private void btnResearch_Click(object sender, EventArgs e)
        {
            Do(EnmWorkType.Research);

        }
        private void btnOther_Click(object sender, EventArgs e)
        {
            Do(EnmWorkType.Other);
        }
        private void Do(EnmWorkType WT)
        {
            if (!isBusy)
            {
                isBusy = true;
                workType = WT;
                stratDT = DateTime.Now;
            }
            else
            {
                endDT = DateTime.Now;
                diffMinutes = endDT.Subtract(stratDT).TotalMinutes;
                isBusy = false;
                //Insert2DB();
                Insert2Screen();
            }
            UILayout();
        }
        private void UILayout()
        {
            if (workType == null)
                return;
            switch (workType)
            {
                case EnmWorkType.Billing:
                    {
                        if (isBusy)
                        {
                            btnBilling.ForeColor = Color.Green;
                            btnFD.Enabled = !isBusy;
                            btnCall.Enabled = !isBusy;
                            btnResearch.Enabled = !isBusy;
                            btnOther.Enabled = !isBusy;
                        }
                        else
                        {
                            btnBilling.ForeColor = Color.Black;
                            btnBilling.Enabled = !isBusy;
                            btnFD.Enabled = !isBusy;
                            btnCall.Enabled = !isBusy;
                            btnResearch.Enabled = !isBusy;
                            btnOther.Enabled = !isBusy;
                        }
                    }
                    break;
                case EnmWorkType.FD:
                    {
                        if (isBusy)
                        {
                            btnFD.ForeColor = Color.Green;
                            btnBilling.Enabled = !isBusy;
                            btnCall.Enabled = !isBusy;
                            btnResearch.Enabled = !isBusy;
                            btnOther.Enabled = !isBusy;
                        }
                        else
                        {
                            btnFD.ForeColor = Color.Black;
                            btnBilling.Enabled = !isBusy;
                            btnFD.Enabled = !isBusy;
                            btnCall.Enabled = !isBusy;
                            btnResearch.Enabled = !isBusy;
                            btnOther.Enabled = !isBusy;
                        }
                    }
                    break;
                case EnmWorkType.Call:
                    {
                        if (isBusy)
                        {
                            btnCall.ForeColor = Color.Green;
                            btnFD.Enabled = !isBusy;
                            btnBilling.Enabled = !isBusy;
                            btnResearch.Enabled = !isBusy;
                            btnOther.Enabled = !isBusy;
                        }
                        else
                        {
                            btnCall.ForeColor = Color.Black;
                            btnBilling.Enabled = !isBusy;
                            btnFD.Enabled = !isBusy;
                            btnCall.Enabled = !isBusy;
                            btnResearch.Enabled = !isBusy;
                            btnOther.Enabled = !isBusy;
                        }
                    }
                    break;
                case EnmWorkType.Research:
                    {
                        if (isBusy)
                        {
                            btnResearch.ForeColor = Color.Green;
                            btnFD.Enabled = !isBusy;
                            btnCall.Enabled = !isBusy;
                            btnBilling.Enabled = !isBusy;
                            btnOther.Enabled = !isBusy;
                        }
                        else
                        {
                            btnResearch.ForeColor = Color.Black;
                            btnBilling.Enabled = !isBusy;
                            btnFD.Enabled = !isBusy;
                            btnCall.Enabled = !isBusy;
                            btnResearch.Enabled = !isBusy;
                            btnOther.Enabled = !isBusy;
                        }
                    }
                    break;
                case EnmWorkType.Other:
                    {
                        if (isBusy)
                        {
                            btnOther.ForeColor = Color.Green;
                            btnFD.Enabled = !isBusy;
                            btnCall.Enabled = !isBusy;
                            btnResearch.Enabled = !isBusy;
                            btnBilling.Enabled = !isBusy;
                        }
                        else
                        {
                            btnOther.ForeColor = Color.Black;
                            btnBilling.Enabled = !isBusy;
                            btnFD.Enabled = !isBusy;
                            btnCall.Enabled = !isBusy;
                            btnResearch.Enabled = !isBusy;
                            btnOther.Enabled = !isBusy;
                        }
                    }
                    break;
            }
        }
        private void Insert2DB()
        {
            string strConnetion = "Data Source=(local);Initial Catalog=TimeMonitoring; Integrated Security=true";
            string strQuery = "insert into WORK_TIME values (@type, @stratDT, @endDT, @diff)";
            using (SqlConnection connection = new SqlConnection(strConnetion))
            {
                SqlCommand command = new SqlCommand(strQuery, connection);
                command.Parameters.AddWithValue("@type", (int)workType);
                command.Parameters.AddWithValue("@stratDT", stratDT);
                command.Parameters.AddWithValue("@endDT", endDT);
                command.Parameters.AddWithValue("@diff", diffMinutes);

                try
                {
                    connection.Open();
                    command.ExecuteNonQuery();
                    connection.Close();
                }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
            }
        }
        private void Insert2Screen()
        {
            var msg = ((int)workType).ToString() + " " + stratDT + " " + endDT + " " + diffMinutes;
            MessageBox.Show(msg);
        }
    }
}
