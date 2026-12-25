using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Tyuiu.AshirovaDA.Sprint7.V13
{
    public partial class FormInfo_ADA : Form
    {
        public FormInfo_ADA()
        {
            InitializeComponent();
            this.Text = "О программе";
        }

        private void buttonCloseInfo_ADA_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
