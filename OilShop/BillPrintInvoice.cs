using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OilShop
{
    public partial class BillPrintInvoice : Form
    {
        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        DBconnection dbcon = new DBconnection();
        SqlDataReader dr;
        frmBillBook fps;

        public static int a;
        private static List<Stream> m_streams;
        private static int m_currentPageIndex = 0;

        public BillPrintInvoice(frmBillBook fp)
        {
            InitializeComponent();

            cn = new SqlConnection(dbcon.MyConnection());
            fps = fp;
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void BillPrintInvoice_Load(object sender, EventArgs e)
        {
            // Fit the whole invoice in the preview (was 100% => top got cut off / needed scrolling)
            this.reportViewer1.ZoomMode = Microsoft.Reporting.WinForms.ZoomMode.FullPage;
            this.reportViewer1.RefreshReport();
        }

        // ---- Data helpers (plain untyped DataTables so new columns flow through) ----

        private DataTable GetInvoiceLines(string table)
        {
            DataTable dt = new DataTable();
            using (SqlConnection c2 = new SqlConnection(dbcon.MyConnection()))
            {
                SqlDataAdapter da = new SqlDataAdapter("select c.id,c.Date,c.Billno,c.cname,c.pcode,p.pname,c.price,c.qty,c.type,c.Total,c.despr,c.pdes,c.bandwazan,c.billwazan,c.bakaya,c.matti,c.bardana,c.remarks from " + table + " as c inner join tblProduct as p on c.pcode = p.pcode where Billno like '" + fps.Billno.Text + "' order by id", c2);
                da.Fill(dt);
            }
            return dt;
        }

        private DataTable GetCustomer()
        {
            DataTable dt = new DataTable();
            using (SqlConnection c2 = new SqlConnection(dbcon.MyConnection()))
            {
                SqlDataAdapter da = new SqlDataAdapter("select * from tblCustomer where cname like '" + fps.cname.Text + "'", c2);
                da.Fill(dt);
            }
            return dt;
        }

        // ---- Sale invoice (Report1.rdlc) ----

        public void loadReportSale()
        {
            try
            {
                this.reportViewer1.LocalReport.DataSources.Clear();
                this.reportViewer1.LocalReport.ReportPath = Application.StartupPath + @"\Reports\Report1.rdlc";
                this.reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("DataSet1", GetInvoiceLines("tblSale")));
                this.reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("DataSet2", GetCustomer()));
                this.reportViewer1.LocalReport.SetParameters(new ReportParameter("type", "ORIGINAL"));
                this.reportViewer1.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.Normal);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void loadReportSaleDirectO()
        {
            try
            {
                LocalReport report = new LocalReport();
                report.DataSources.Clear();
                report.ReportPath = Application.StartupPath + @"\Reports\Report1.rdlc";
                report.DataSources.Add(new ReportDataSource("DataSet1", GetInvoiceLines("tblSale")));
                report.DataSources.Add(new ReportDataSource("DataSet2", GetCustomer()));
                report.SetParameters(new ReportParameter("type", "ORIGINAL"));
                PrintToPrinter(report);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void loadReportSaleDirectD()
        {
            try
            {
                LocalReport report = new LocalReport();
                report.DataSources.Clear();
                report.ReportPath = Application.StartupPath + @"\Reports\Report1.rdlc";
                report.DataSources.Add(new ReportDataSource("DataSet1", GetInvoiceLines("tblSale")));
                report.DataSources.Add(new ReportDataSource("DataSet2", GetCustomer()));
                report.SetParameters(new ReportParameter("type", "DUPLICATE"));
                PrintToPrinter(report);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // ---- Purchase invoice (SaleInvoice.rdlc) ----

        public void loadReportPurchase()
        {
            try
            {
                this.reportViewer1.LocalReport.DataSources.Clear();
                this.reportViewer1.LocalReport.ReportPath = Application.StartupPath + @"\Reports\SaleInvoice.rdlc";
                this.reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("DataSet1", GetInvoiceLines("tblPurchase")));
                this.reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("DataSet2", GetCustomer()));
                this.reportViewer1.LocalReport.SetParameters(new ReportParameter("typee", "ORIGINAL"));
                this.reportViewer1.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.Normal);
            }
            catch (Exception ex)
            {
                cn.Close();
                MessageBox.Show(ex.Message);
            }
        }

        public void loadReportPurchaseDirectO()
        {
            try
            {
                LocalReport report = new LocalReport();
                report.DataSources.Clear();
                report.ReportPath = Application.StartupPath + @"\Reports\SaleInvoice.rdlc";
                report.DataSources.Add(new ReportDataSource("DataSet1", GetInvoiceLines("tblPurchase")));
                report.DataSources.Add(new ReportDataSource("DataSet2", GetCustomer()));
                report.SetParameters(new ReportParameter("typee", "ORIGINAL"));
                PrintToPrinter(report);
            }
            catch (Exception ex)
            {
                cn.Close();
                MessageBox.Show(ex.Message);
            }
        }

        public void loadReportPurchaseDirectD()
        {
            try
            {
                LocalReport report = new LocalReport();
                report.DataSources.Clear();
                report.ReportPath = Application.StartupPath + @"\Reports\SaleInvoice.rdlc";
                report.DataSources.Add(new ReportDataSource("DataSet1", GetInvoiceLines("tblPurchase")));
                report.DataSources.Add(new ReportDataSource("DataSet2", GetCustomer()));
                report.SetParameters(new ReportParameter("typee", "DUPLICATE"));
                PrintToPrinter(report);
            }
            catch (Exception ex)
            {
                cn.Close();
                MessageBox.Show(ex.Message);
            }
        }

        private void reportViewer1_Load(object sender, EventArgs e)
        {

        }

        public static void PrintToPrinter(LocalReport report)
        {
            Export(report);

        }

        public static void Export(LocalReport report, bool print = true)
        {



            string deviceInfo =
                $@"<DeviceInfo>
                    <OutputFormat>EMF</OutputFormat>
                   <PageWidth>8.5in</PageWidth>
                <PageHeight>11in</PageHeight>
                  <MarginTop>0.2in</MarginTop>
                <MarginLeft>0.2in</MarginLeft>
                <MarginRight>0in</MarginRight>
                <MarginBottom>0.2in</MarginBottom>
                </DeviceInfo>";



            Warning[] warnings;
            m_streams = new List<Stream>();
            report.Render("Image", deviceInfo, CreateStream, out warnings);
            foreach (Stream stream in m_streams)
                stream.Position = 0;

            if (print)
            {
                Print();
            }
        }


        public static void Print()
        {
            if (m_streams == null || m_streams.Count == 0)
                throw new Exception("Error: no stream to print.");
            PrintDocument printDoc = new PrintDocument();
            if (!printDoc.PrinterSettings.IsValid)
            {
                throw new Exception("Error: cannot find the default printer.");
            }
            else
            {
                printDoc.PrintPage += new PrintPageEventHandler(PrintPage);
                m_currentPageIndex = 0;
                printDoc.Print();
            }
        }

        public static Stream CreateStream(string name, string fileNameExtension, Encoding encoding, string mimeType, bool willSeek)
        {
            Stream stream = new MemoryStream();
            m_streams.Add(stream);
            return stream;
        }

        public static void PrintPage(object sender, PrintPageEventArgs ev)
        {
            Metafile pageImage = new
               Metafile(m_streams[m_currentPageIndex]);

            // Adjust rectangular area with printer margins.
            Rectangle adjustedRect = new Rectangle(
                ev.PageBounds.Left - (int)ev.PageSettings.HardMarginX,
                ev.PageBounds.Top - (int)ev.PageSettings.HardMarginY,
                ev.PageBounds.Width,
                ev.PageBounds.Height);

            // Draw a white background for the report
            ev.Graphics.FillRectangle(Brushes.White, adjustedRect);

            // Draw the report content
            ev.Graphics.DrawImage(pageImage, adjustedRect);

            // Prepare for the next page. Make sure we haven't hit the end.
            m_currentPageIndex++;
            ev.HasMorePages = (m_currentPageIndex < m_streams.Count);
        }

        public static void DisposePrint()
        {
            if (m_streams != null)
            {
                foreach (Stream stream in m_streams)
                    stream.Close();
                m_streams = null;
            }
        }

    }
}
