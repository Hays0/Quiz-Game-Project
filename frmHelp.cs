using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace whatgramming
{
    public partial class frmHelp : Form
    {
        public frmHelp()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void btnExitHelp_Click(object sender, EventArgs e)
        {
            frmMainMenu mainMenu = new frmMainMenu();
            mainMenu.Show();
            this.Hide();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmLevel1 level1 = new frmLevel1();
            level1.Show();
            this.Hide();
        }

        private void btnLvl3Help_Click(object sender, EventArgs e)
        {
            frmLevel3 level3 = new frmLevel3();
            level3.Show();
            this.Hide();
        }

        private void frmHelp_Load(object sender, EventArgs e)
        {

        }

        private void btnLvl2Help_Click(object sender, EventArgs e)
        {
            frmLevel2 level2 = new frmLevel2();
            level2.Show();
            this.Hide();
        }
    }
}
