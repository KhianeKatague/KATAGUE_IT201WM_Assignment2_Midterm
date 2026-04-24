using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using KATAGUE_IT201WM_Assignment2_Midterm.Forms;

namespace KATAGUE_IT201WM_Assignment2_Midterm
{
    public partial class MDIProductivityDashboard : Form
    {
        public MDIProductivityDashboard()
        {
            InitializeComponent();
        }
        private void MDIProductivityDashboard_Load(object sender, EventArgs e)
        {

        }

        // Function to show child forms
        public void ShowChildForm(Type formType)
        {
            // Check for existing child of the same type
            Form existing = MdiChildren.FirstOrDefault(f => f.GetType() == formType);
            if (existing != null)
            {
                existing.Activate();
                MessageBox.Show("Window cannot be opened as it already exists.", "Window Already Exists", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Create and show new child
            Form childForm = (Form)Activator.CreateInstance(formType);
            childForm.MdiParent = this;
            childForm.Show();
        }

        // ==================================================
        // Menu strip event handlers
        // ==================================================

        private void dailyPlannerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowChildForm(typeof(DailyPlanner));
        }

        private void habitTrackerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowChildForm(typeof(HabitTracker));
        }

        private void notesJournalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowChildForm(typeof(Journal));
        }

        private void focusTimerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowChildForm(typeof(FocusTimer));
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cascadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
        }

        private void tileHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void tileVerticalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileVertical);
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowChildForm(typeof(About));
        }

        // ==================================================
        // Tool strip event handlers
        // ==================================================
        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            ShowChildForm(typeof(DailyPlanner));
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            ShowChildForm(typeof(HabitTracker));
        }

        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            ShowChildForm(typeof(Journal));

        }

        private void toolStripButton4_Click(object sender, EventArgs e)
        {
            ShowChildForm(typeof(FocusTimer));
        }

        private void toolStripButton5_Click_1(object sender, EventArgs e)
        {
            ShowChildForm(typeof(About));
        }
    }
}
