using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MJERP.Suppliers;
using static MJERP.Reports.UCReportViewer;

namespace MJERP.Reports
{
    public partial class UCReports : UserControl
    {
        private MainForm mainForm;
        public UCReports(MainForm  m)
        {
            InitializeComponent();
            mainForm = m;
        }


        private void panel2_MouseEnter(object sender, EventArgs e)
        {
            panel3.BackColor = Color.FromArgb(94, 175, 105);
        }


        private void panel2_MouseLeave(object sender, EventArgs e)
        {
            panel3.BackColor = Color.Black;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            UCReportViewer uc = new UCReportViewer(mainForm, ReportModule.Inventory); // اسم اليوزر كنترول مالك

            uc.Dock = DockStyle.Fill; // ياخذ كل المساحة

           mainForm. MainPanel.Controls.Clear(); // تنظيف

           mainForm. MainPanel.Controls.Add(uc); // إضافة اليوزر كنترول
        }

        private void button2_Click(object sender, EventArgs e)
        {
            UCReportViewer uc = new UCReportViewer(mainForm, ReportModule.Products); // اسم اليوزر كنترول مالك

            uc.Dock = DockStyle.Fill; // ياخذ كل المساحة

            mainForm.MainPanel.Controls.Clear(); // تنظيف

            mainForm.MainPanel.Controls.Add(uc); // إضافة اليوزر كنترول
        }

        private void button3_Click(object sender, EventArgs e)
        {
            UCReportViewer uc = new UCReportViewer(mainForm, ReportModule.Purchase); // اسم اليوزر كنترول مالك

            uc.Dock = DockStyle.Fill; // ياخذ كل المساحة

            mainForm.MainPanel.Controls.Clear(); // تنظيف

            mainForm.MainPanel.Controls.Add(uc); // إضافة اليوزر كنترول
        }

        private void button4_Click(object sender, EventArgs e)
        {
            UCReportViewer uc = new UCReportViewer(mainForm, ReportModule.Sales); // اسم اليوزر كنترول مالك

            uc.Dock = DockStyle.Fill; // ياخذ كل المساحة

            mainForm.MainPanel.Controls.Clear(); // تنظيف

            mainForm.MainPanel.Controls.Add(uc); // إضافة اليوزر كنترول
        }

        private void button7_Click(object sender, EventArgs e)
        {
            UCReportViewer uc = new UCReportViewer(mainForm, ReportModule.Suppliers); // اسم اليوزر كنترول مالك

            uc.Dock = DockStyle.Fill; // ياخذ كل المساحة

            mainForm.MainPanel.Controls.Clear(); // تنظيف

            mainForm.MainPanel.Controls.Add(uc); // إضافة اليوزر كنترول
        }

        private void button6_Click(object sender, EventArgs e)
        {
            UCReportViewer uc = new UCReportViewer(mainForm, ReportModule.Customers); // اسم اليوزر كنترول مالك

            uc.Dock = DockStyle.Fill; // ياخذ كل المساحة

            mainForm.MainPanel.Controls.Clear(); // تنظيف

            mainForm.MainPanel.Controls.Add(uc); // إضافة اليوزر كنترول
        }

        private void button5_Click(object sender, EventArgs e)
        {
            UCReportViewer uc = new UCReportViewer(mainForm, ReportModule.Financial); // اسم اليوزر كنترول مالك

            uc.Dock = DockStyle.Fill; // ياخذ كل المساحة

            mainForm.MainPanel.Controls.Clear(); // تنظيف

            mainForm.MainPanel.Controls.Add(uc); // إضافة اليوزر كنترول
        }
    }
}
