using CrystalDecisions.CrystalReports.Engine;
using System;
using System.Windows.Forms;

namespace MMelectrical
{
    public partial class CrystalReportViewerForm : Form
    {
        public CrystalReportViewerForm()
        {
            InitializeComponent();
        }

        private void CrystalReportViewerForm_Load(object sender, EventArgs e)
        {
            try
            {
                // Create an instance of ReportDocument
                ReportDocument reportDocument = new ReportDocument();

                // Load the Crystal Report file (make sure to provide the correct path)
                reportDocument.Load(@"C:\path_to_report\CrystalReport1.rpt");

                // Optionally, you can set parameters for the report
                // reportDocument.SetParameterValue("ParameterName", "Value");

                // Assign the report to the CrystalReportViewer control
                crystalReportViewer1.ReportSource = reportDocument;
                crystalReportViewer1.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading report: " + ex.Message);
            }
        }

        private void crystalReportViewer1_Load(object sender, EventArgs e)
        {

        }
    }
}
