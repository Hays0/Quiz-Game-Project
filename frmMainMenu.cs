using System.Diagnostics.Tracing;
using System.Runtime.CompilerServices;

namespace whatgramming
{
    public partial class frmMainMenu : Form
    {
       

        public frmMainMenu()
        {
            InitializeComponent();
        }


        private void frmMainMenu_Load(object sender, EventArgs e)
        {


        }

        //------------------------------------------------------------------------------------------------------//


        // BUTTONS BUTTONS BUTTONS BUTTONS BUTTONS BUTTONS BUTTONS BUTTONS BUTTONS BUTTONS BUTTONS BUTTONS
        // LEVEL1
        private void btnLevel1_Click(object sender, EventArgs e)
        {
            frmLevel1 Level1 = new frmLevel1();
            Level1.Show();
            this.Hide();
        }

        // LEVEL2
        private void btnLevel2_Click(object sender, EventArgs e)
        {
            frmLevel2 Level2 = new frmLevel2();
            Level2.Show();
            this.Hide();
        }

        // LEVEL3
        private void btnLevel3_Click(object sender, EventArgs e)
        {
            frmLevel3 Level3 = new frmLevel3();
            Level3.Show();
            this.Hide();
        }

        // HELP SCREEN
        private void btnHelp_Click(object sender, EventArgs e)
        {
            frmHelp Help = new frmHelp();
            Help.Show();
            this.Hide();
        }

        // CLOSE PROGRAM
        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void picQuestion_Click(object sender, EventArgs e)
        {
            this.Close();
        }




        //------------------------------------------------------------------------------------------------------//


    }
}




//  int iCount = 0;


//   private void btnCount_Click(object sender, EventArgs e)
//   {
//       iCount++;
//       btnLevel1.Text = "Level " + iCount;
//   }

//   private void I_Click(object sender, EventArgs e)
//   {

//   }