using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Topic_13___Checkboxes
{
    public partial class mainForm : Form
    {
        public mainForm()
        {
            InitializeComponent();
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (chkStarTrek.Checked && !chkStarWars.Checked)
            {
                lblResults.Text = "You like only Star Trek!";
            }
            else if (!chkStarTrek.Checked && chkStarWars.Checked) // Only chkStarWars is selected
            {
                lblResults.Text = "You like only Star Wars!";
            }
            else if (chkStarTrek.Checked && chkStarWars.Checked) // Both are checked
            {
                lblResults.Text = "You are truly a person of culture.";
            }
            else if (!chkStarTrek.Checked && !chkStarWars.Checked) // Neither is checked
            {
                lblResults.Text = "You have much to learn.";
            }
        }
    }
}
