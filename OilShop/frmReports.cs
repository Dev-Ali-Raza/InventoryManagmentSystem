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

namespace OilShop
{
    public partial class frmReports : Form
    {
        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        DBconnection dbcon = new DBconnection();
        SqlDataReader dr;
        public frmReports()
        {
            InitializeComponent();

            cn = new SqlConnection(dbcon.MyConnection());
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void frmReports_Load(object sender, EventArgs e)
        {
            getcustomer();
            getproductname();
            gettypedata();
        }

        public void gettypedata()
        {
            cn.Open();
            cm = new SqlCommand("select * from tblProductType", cn);
            SqlDataAdapter da = new SqlDataAdapter(cm);
            DataSet ds = new DataSet();
            da.Fill(ds);
            producttype.ValueMember = "ptype";
            producttype.DisplayMember = "ptype";
            producttype.DataSource = ds.Tables[0];
            producttype.Enabled = true;
            this.producttype.SelectedIndex = -1;
            cm.ExecuteNonQuery();
            cn.Close();

        }

        public void getcustomer()
        {
            cn.Open();
            cm = new SqlCommand("select cname from tblCustomer where cname like '%" + txtCustomer.Text + "%'  order by cname", cn);
            SqlDataAdapter da = new SqlDataAdapter(cm);
            DataSet ds = new DataSet();
            da.Fill(ds);
            customerbox.ValueMember = "cname";
            customerbox.DisplayMember = "cname";
            customerbox.DataSource = ds.Tables[0];
            customerbox.Enabled = true;
            this.customerbox.SelectedIndex = -1;
            cm.ExecuteNonQuery();
            cn.Close();
        }
        private void getproductname()
        {
            cn.Open();
            cm = new SqlCommand("SELECT pname from tblProduct where pname like '%"+txtProduct.Text+"%' order by pname asc ", cn);
            SqlDataAdapter da = new SqlDataAdapter(cm);
            DataSet ds = new DataSet();
            da.Fill(ds);
            productbox.ValueMember = "pname";
            productbox.DisplayMember = "pname";
            cn.Close();
            productbox.DataSource = ds.Tables[0];

            productbox.Enabled = true;
            this.productbox.SelectedIndex = -1;
            cn.Open();
            cm.ExecuteNonQuery();
            cn.Close();
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            frmReportViewer bp = new frmReportViewer(this);
            bp.loadDailySale();
            bp.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (productbox.SelectedValue != null)
            {
                frmReportViewer bp = new frmReportViewer(this);
                bp.loadSaleProductWise();
                bp.ShowDialog();
            }
            else
            {
                MessageBox.Show("PLEASE SELECT ANY PRODUCT");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (customerbox.SelectedItem != null)
            { 

                frmReportViewer bp = new frmReportViewer(this);
                bp.loadSaleCustomerWise();
                bp.ShowDialog();
            }
            else
            {
                MessageBox.Show("PLEASE SELECT ANY CUSTOMER");
            }
}

        private void dailypurchase_Click(object sender, EventArgs e)
        {
            
                frmReportViewer bp = new frmReportViewer(this);
                bp.loadDailyPurchase();
                bp.ShowDialog();
           
        }

        private void purchaseproduct_Click(object sender, EventArgs e)
        {
            if (productbox.SelectedValue != null)
            {
                frmReportViewer bp = new frmReportViewer(this);
                bp.loadPurchaseProductWise();
                bp.ShowDialog();
            }
            else
            {
                MessageBox.Show("PLEASE SELECT ANY PRODUCT");
            }
        }

        private void purchasecustomer_Click(object sender, EventArgs e)
        {
            if (customerbox.SelectedValue != null)
            {
                frmReportViewer bp = new frmReportViewer(this);
                bp.loadPurchaseCustomerWise();
                bp.ShowDialog();
            }
            else
            {
                MessageBox.Show("PLEASE SELECT ANY CUSTOMER");
            }
        }

        private void productwisestock_Click(object sender, EventArgs e)
        {
            if (productbox.SelectedValue != null)
            {
                frmReportViewer bp = new frmReportViewer(this);
                Stocking();
                bp.loadstockwithproduct();
                bp.ShowDialog();
            }
            else
            {
                MessageBox.Show("PLEASE SELECT ANY PRODUCT");
            }
        }

        private void productswise_Click(object sender, EventArgs e)
        {
                frmReportViewer bp = new frmReportViewer(this);
                Stocking();
                bp.loadstockwithproducts();
                bp.ShowDialog();
          

        }

        public void Stocking()
        {
            try
            {
                // Stock = purchased - sold - raw consumed by conversions + finished produced by conversions.
                // Conversions must be included or this recalculation wipes every conversion's effect on stock.
                cn.Open();
                cm = new SqlCommand(@"update p set qty = ISNULL(pu.q,0) - ISNULL(sa.q,0) - ISNULL(cr.q,0) + ISNULL(cf.q,0)
                    from tblProduct p
                    left join (select pcode, sum(qty) as q from tblPurchase group by pcode) pu on pu.pcode = p.pcode
                    left join (select pcode, sum(qty) as q from tblSale group by pcode) sa on sa.pcode = p.pcode
                    left join (select pcode, sum(qty) as q from tblConversion where side = 'RAW' group by pcode) cr on cr.pcode = p.pcode
                    left join (select pcode, sum(qty) as q from tblConversion where side = 'FIN' group by pcode) cf on cf.pcode = p.pcode", cn);
                cm.ExecuteNonQuery();
                cn.Close();
                Costing.RecalcAll();
            }
            catch (Exception ex)
            {
                cn.Close();
                MessageBox.Show(ex.Message);
            }
        }
        private void profitratoio_Click(object sender, EventArgs e)
        {
            profit();
            frmReportViewer bp = new frmReportViewer(this);
            bp.loadProfit();
            bp.ShowDialog();
        }

        // A conversion moves value between products, so it counts on both sides:
        // the finished item is bought in at cost (side FIN) and the raw item is issued out at cost (side RAW).
        // Charge lines (side EXP) are already inside the finished cost, so they are never counted again here.
        const string PROFITSQL = @"insert into tblProfit (pname,purchase,sale,profit)
            select p.pname,
                   ISNULL(pu.t,0) + ISNULL(cf.t,0),
                   ISNULL(sa.t,0) + ISNULL(cr.t,0),
                   (ISNULL(sa.t,0) + ISNULL(cr.t,0)) - (ISNULL(pu.t,0) + ISNULL(cf.t,0))
            from tblProduct p
            left join (select pcode, sum(Total) t from tblPurchase where Date between @d1 and @d2 group by pcode) pu on pu.pcode = p.pcode
            left join (select pcode, sum(Total) t from tblSale     where Date between @d1 and @d2 group by pcode) sa on sa.pcode = p.pcode
            left join (select pcode, sum(total) t from tblConversion where side = 'FIN' and Date between @d1 and @d2 group by pcode) cf on cf.pcode = p.pcode
            left join (select pcode, sum(total) t from tblConversion where side = 'RAW' and Date between @d1 and @d2 group by pcode) cr on cr.pcode = p.pcode
            where @pname is null or p.pname = @pname
            order by p.pname";

        private void buildprofit(string pname, DateTime d1, DateTime d2)
        {
            try
            {
                cn.Open();
                cm = new SqlCommand("delete from tblProfit", cn);
                cm.ExecuteNonQuery();
                cm = new SqlCommand(PROFITSQL, cn);
                cm.Parameters.AddWithValue("@pname", (object)pname ?? DBNull.Value);
                cm.Parameters.AddWithValue("@d1", d1);
                cm.Parameters.AddWithValue("@d2", d2);
                cm.ExecuteNonQuery();
                cn.Close();
            }
            catch (Exception ex)
            {
                cn.Close();
                MessageBox.Show(ex.Message);
            }
        }

        public void profit()
        {
            buildprofit(null, new DateTime(2000, 1, 1), new DateTime(2099, 12, 31));
        }

        // Company total for the date range: real trading only. Internal conversions are NOT sales,
        // so they are excluded here; the cash charges booked on them (side EXP) are a real cost and are included.
        public void profitMonthly()
        {
            try
            {
                cn.Open();
                cm = new SqlCommand("delete from tblProfit", cn);
                cm.ExecuteNonQuery();
                cm = new SqlCommand(@"insert into tblProfit (pname,purchase,sale,profit)
                    select 'ALL PRODUCT', pur, sal, sal - pur from (
                      select
                        (select ISNULL(sum(Total),0) from tblPurchase where Date between @d1 and @d2)
                      + (select ISNULL(sum(total),0) from tblConversion where side = 'EXP' and Date between @d1 and @d2) as pur,
                        (select ISNULL(sum(Total),0) from tblSale where Date between @d1 and @d2) as sal) x", cn);
                cm.Parameters.AddWithValue("@d1", date1.Value.Date);
                cm.Parameters.AddWithValue("@d2", date2.Value.Date.AddDays(1).AddSeconds(-1));
                cm.ExecuteNonQuery();
                cn.Close();
            }
            catch (Exception ex)
            {
                cn.Close();
                MessageBox.Show(ex.Message);
            }
        }

        public void profitproductwise()
        {
            if (productbox.SelectedValue != null)
            {
                buildprofit(productbox.SelectedValue.ToString(), new DateTime(2000, 1, 1), new DateTime(2099, 12, 31));
            }
            else
            {
                MessageBox.Show("PLEASE SELECT ANY PRODUCT");
            }
            }

        


        private void btnprofit_Click(object sender, EventArgs e)
        {
            profitproductwise();
            frmReportViewer bp = new frmReportViewer(this);
            bp.loadProfit();
            bp.ShowDialog();
        }

        private void txtProduct_TextChanged(object sender, EventArgs e)
        {
            getproductname();
        }

        private void txtCustomer_TextChanged(object sender, EventArgs e)
        {
            getcustomer();
        }

        private void allproductsstock_Click(object sender, EventArgs e)
        {

            frmReportViewer bp = new frmReportViewer(this);
            Stocking();
            bp.loadstockwithproductsall();
            bp.ShowDialog();
        }

        private void btntypestock_Click(object sender, EventArgs e)
        {
            if (producttype.SelectedValue != null)
            {
                frmReportViewer bp = new frmReportViewer(this);
                Stocking();
                bp.loadstockwithproducttype();
                bp.ShowDialog();
            }
            else
            {
                MessageBox.Show("PLEASE SELECT ANY PRODUCT TYPE");
            }
        }

        private void btnprofitdate_Click(object sender, EventArgs e)
        {
            profitMonthly();
            frmReportViewer bp = new frmReportViewer(this);
            bp.loadProfit();
            bp.ShowDialog();
        }

        public void compsode()
        {
            cn.Open();
            cm = new SqlCommand("update tblSodaReport set status = 'COMPLETED' where qty = '0' ",cn);
            cm.ExecuteNonQuery();
            cn.Close();


            cn.Open();
            cm = new SqlCommand("update tblSodaReport set status = 'REMAINING' where qty != '0' ", cn);
            cm.ExecuteNonQuery();
            cn.Close();

        }

        private void button6_Click(object sender, EventArgs e)
        {
            compsode();
            frmReportViewer bp = new frmReportViewer(this);
            bp.loadCompleteSodaReport();
            bp.ShowDialog();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            compsode();
            frmReportViewer bp = new frmReportViewer(this);
            bp.loadReamingSodaReport();
            bp.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            compsode();
            frmReportViewer bp = new frmReportViewer(this);
            bp.loadProductWiseSodaReport();
            bp.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            compsode();
            frmReportViewer bp = new frmReportViewer(this);
            bp.loadPartwiseSodaReport();
            bp.ShowDialog();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            compsode();
            frmReportViewer bp = new frmReportViewer(this);
            bp.loadProductWiseSodaReportcomp();
            bp.ShowDialog();

        }

        private void button7_Click(object sender, EventArgs e)
        {
            compsode();
            frmReportViewer bp = new frmReportViewer(this);
            bp.loadPartwiseSodaReportcomp();
            bp.ShowDialog();
        }
    }
}
