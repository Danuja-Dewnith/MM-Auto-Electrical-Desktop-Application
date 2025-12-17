using CrystalDecisions.CrystalReports.Engine;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MMelectrical
{
    public partial class service_report : Form
    {
        public service_report()
        {
            InitializeComponent();
        }

        private void service_report_Load(object sender, EventArgs e)
        {

        }

        private void crystalReportViewer1_Load(object sender, EventArgs e)
        {
            try
            {
                // Create an instance of the ReportDocument class
                ReportDocument reportDocument = new ReportDocument();

                // Load the report (replace the path with your actual report path)
                reportDocument.Load(@"C:\path_to_report\service3.rpt");

                // Optionally, set any parameters for the report if necessary
                // reportDocument.SetParameterValue("parameter_name", "parameter_value");

                // Assign the report to the CrystalReportViewer
                crystalReportViewer1.ReportSource = reportDocument;
                crystalReportViewer1.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading report: " + ex.Message);
            }
        }

    }
}
