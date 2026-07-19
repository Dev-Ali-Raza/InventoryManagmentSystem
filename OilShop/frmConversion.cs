using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace OilShop
{
    public partial class frmConversion : Form
    {
        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        DBconnection dbcon = new DBconnection();
        SqlDataReader dr;
        Form1 f1;
        long editingConvNo = 0;
        bool loading = false;
        Dictionary<string, bool> touched = new Dictionary<string, bool>();
        // raw qty of the conversion being edited, per pcode - that qty is back in stock once the edit is saved
        Dictionary<string, double> oldRawQty = new Dictionary<string, double>();

        public frmConversion(Form1 ff)
        {
            InitializeComponent();
            cn = new SqlConnection(dbcon.MyConnection());
            f1 = ff;

            lines.Columns.Add("c0", "pcode");
            lines.Columns.Add("c1", "ITEM");
            lines.Columns.Add("c2", "QTY");
            lines.Columns.Add("c3", "PRICE");
            lines.Columns.Add("c4", "AMOUNT");
            lines.Columns["c0"].Visible = false;
            lines.Columns["c1"].Width = 250;
            lines.Columns["c2"].Width = 100;
            lines.Columns["c3"].Width = 110;
            lines.Columns["c4"].Width = 140;

            flines.Columns.Add("f0", "pcode");
            flines.Columns.Add("f1", "ITEM");
            flines.Columns.Add("f2", "QTY");
            flines.Columns.Add("f3", "PRICE");
            flines.Columns.Add("f4", "AMOUNT");
            flines.Columns["f0"].Visible = false;
            flines.Columns["f1"].Width = 245;
            flines.Columns["f2"].Width = 100;
            flines.Columns["f3"].Width = 110;
            flines.Columns["f4"].Width = 140;

            history.Columns.Add("h0", "CONV NO");
            history.Columns.Add("h1", "DATE");
            history.Columns.Add("h2", "TYPE");
            history.Columns.Add("h3", "ITEM");
            history.Columns.Add("h4", "QTY");
            history.Columns.Add("h5", "PRICE");
            history.Columns.Add("h6", "AMOUNT");
            history.Columns["h0"].Width = 80;
            history.Columns["h1"].Width = 95;
            history.Columns["h2"].Width = 75;
            history.Columns["h3"].Width = 230;
            history.Columns["h4"].Width = 85;
            history.Columns["h5"].Width = 95;
            history.Columns["h6"].Width = 120;

            stockgrid.Columns.Add("s0", "ITEM");
            stockgrid.Columns.Add("s1", "TYPE");
            stockgrid.Columns.Add("s2", "STOCK");
            stockgrid.Columns.Add("s3", "COST");
            stockgrid.Columns["s0"].Width = 150;
            stockgrid.Columns["s1"].Width = 80;
            stockgrid.Columns["s2"].Width = 70;
            stockgrid.Columns["s3"].Width = 70;
        }

        private void frmConversion_Load(object sender, EventArgs e)
        {
            getconvno();
            getfinished();
            getraw();
            LoadHistory();
            LoadStock();
            rawname.Focus();
        }

        private void frmConversion_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F2)
            {
                btnSave.PerformClick();
            }
            else if (e.KeyCode == Keys.F3)
            {
                btnNew.PerformClick();
            }
        }

        public void getconvno()
        {
            try
            {
                cn.Open();
                cm = new SqlCommand("select ISNULL(MAX(ConvNo),0) + 1 from tblConversion", cn);
                convno.Text = cm.ExecuteScalar().ToString();
                cn.Close();
            }
            catch (Exception ex)
            {
                cn.Close();
                MessageBox.Show(ex.Message);
            }
        }

        public void getfinished()
        {
            try
            {
                cn.Open();
                cm = new SqlCommand("select pname from tblProduct where ptype = @ptype order by pname", cn);
                cm.Parameters.AddWithValue("@ptype", "FINISHED");
                SqlDataAdapter da = new SqlDataAdapter(cm);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cn.Close();
                finname.ValueMember = "pname";
                finname.DisplayMember = "pname";
                finname.DataSource = ds.Tables[0];
                this.finname.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                cn.Close();
                MessageBox.Show(ex.Message);
            }
        }

        public void getraw()
        {
            try
            {
                cn.Open();
                cm = new SqlCommand("select pname from tblProduct where ptype = @ptype order by pname", cn);
                cm.Parameters.AddWithValue("@ptype", "RAW");
                SqlDataAdapter da = new SqlDataAdapter(cm);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cn.Close();
                rawname.ValueMember = "pname";
                rawname.DisplayMember = "pname";
                rawname.DataSource = ds.Tables[0];
                this.rawname.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                cn.Close();
                MessageBox.Show(ex.Message);
            }
        }

        private DataTable getproduct(string pname, string ptype)
        {
            cn.Open();
            cm = new SqlCommand("select pcode, ISNULL(qty,0) as qty, ISNULL(cprice,0) as cprice from tblProduct where pname = @pname and ptype = @ptype", cn);
            cm.Parameters.AddWithValue("@pname", pname);
            cm.Parameters.AddWithValue("@ptype", ptype);
            SqlDataAdapter da = new SqlDataAdapter(cm);
            DataTable dt = new DataTable();
            da.Fill(dt);
            cn.Close();
            return dt;
        }

        private void number_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 46 || e.KeyChar == 8)
            {
                return;
            }
            if ((e.KeyChar < 48) || (e.KeyChar > 57))
            {
                e.Handled = true;
            }
        }

        private void gonext(KeyEventArgs e, Control next)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                next.Focus();
            }
        }

        private void date1_KeyDown(object sender, KeyEventArgs e)
        {
            gonext(e, despr);
        }

        private void despr_KeyDown(object sender, KeyEventArgs e)
        {
            gonext(e, rawname);
        }

        private void rawname_KeyDown(object sender, KeyEventArgs e)
        {
            gonext(e, rawqty);
        }

        private void rawqty_KeyDown(object sender, KeyEventArgs e)
        {
            gonext(e, rawprice);
        }

        private void rawprice_KeyDown(object sender, KeyEventArgs e)
        {
            gonext(e, rawamt);
        }

        private void rawamt_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                btnAddRaw.PerformClick();
            }
        }

        private void finname_KeyDown(object sender, KeyEventArgs e)
        {
            gonext(e, finqty);
        }

        private void finqty_KeyDown(object sender, KeyEventArgs e)
        {
            gonext(e, finprice);
        }

        private void finprice_KeyDown(object sender, KeyEventArgs e)
        {
            gonext(e, finamt);
        }

        private void finamt_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                btnAddFin.PerformClick();
            }
        }

        private void searchconv_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                btnLoad.PerformClick();
            }
        }

        private void rawcalc_TextChanged(object sender, EventArgs e)
        {
            if (loading)
            {
                return;
            }
            double q, p;
            if (double.TryParse(rawqty.Text, out q) && double.TryParse(rawprice.Text, out p) && q > 0)
            {
                rawamt.Text = (q * p).ToString("0.00");
            }
        }

        private void fincalc_TextChanged(object sender, EventArgs e)
        {
            if (loading)
            {
                return;
            }
            double q, p;
            if (double.TryParse(finqty.Text, out q) && double.TryParse(finprice.Text, out p) && q > 0)
            {
                finamt.Text = (q * p).ToString("0.00");
            }
        }

        private void rawname_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (rawname.Text.Trim() == string.Empty)
            {
                rawinfo.Text = "STOCK : 0    PRICE : 0";
                return;
            }
            try
            {
                DataTable dt = getproduct(rawname.Text.Trim(), "RAW");
                if (dt.Rows.Count > 0)
                {
                    rawinfo.Text = "STOCK : " + dt.Rows[0]["qty"].ToString() + "    PRICE : " + dt.Rows[0]["cprice"].ToString();
                    rawprice.Text = dt.Rows[0]["cprice"].ToString();
                }
            }
            catch (Exception ex)
            {
                cn.Close();
                MessageBox.Show(ex.Message);
            }
        }

        private void finname_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (finname.Text.Trim() == string.Empty)
            {
                fininfo.Text = "STOCK : 0    PRICE : 0";
                return;
            }
            try
            {
                DataTable dt = getproduct(finname.Text.Trim(), "FINISHED");
                if (dt.Rows.Count > 0)
                {
                    fininfo.Text = "STOCK : " + dt.Rows[0]["qty"].ToString() + "    PRICE : " + dt.Rows[0]["cprice"].ToString();
                }
            }
            catch (Exception ex)
            {
                cn.Close();
                MessageBox.Show(ex.Message);
            }
        }

        private double gridtotal(DataGridView g)
        {
            double t = 0;
            for (int i = 0; i < g.Rows.Count; i++)
            {
                t += double.Parse(g.Rows[i].Cells[4].Value.ToString());
            }
            return t;
        }

        public void gettotals()
        {
            double rawT = gridtotal(lines);
            double finT = gridtotal(flines);
            double diff = rawT - finT;
            totalraw.Text = "RAW TOTAL : " + rawT.ToString("#,#0.00");
            totalfin.Text = "FINISHED TOTAL : " + finT.ToString("#,#0.00");
            if (Math.Abs(diff) < 0.5)
            {
                lblremain.ForeColor = Color.Green;
                lblremain.Text = "BALANCED";
            }
            else
            {
                lblremain.ForeColor = Color.Navy;
                lblremain.Text = "DIFFERENCE : " + diff.ToString("#,#0.00");
            }
        }

        private void btnAddRaw_Click(object sender, EventArgs e)
        {
            string nm = rawname.Text.Trim();
            if (nm == string.Empty)
            {
                MessageBox.Show("PLEASE SELECT RAW MATERIAL");
                rawname.Focus();
                return;
            }
            try
            {
                double q = 0, pr = 0, amt = 0;
                double.TryParse(rawqty.Text, out q);
                double.TryParse(rawprice.Text, out pr);
                if (!double.TryParse(rawamt.Text, out amt))
                {
                    amt = q * pr;
                }
                if (q <= 0 && amt <= 0)
                {
                    MessageBox.Show("ENTER QTY AND PRICE, OR ENTER AN AMOUNT ONLY");
                    rawqty.Focus();
                    return;
                }
                DataTable dt = getproduct(nm, "RAW");
                if (dt.Rows.Count < 1)
                {
                    MessageBox.Show("ITEM NOT FOUND IN RAW LIST. CREATE IT IN THE PRODUCT SCREEN AS RAW.");
                    rawname.Focus();
                    return;
                }
                string code = dt.Rows[0]["pcode"].ToString();
                if (q > 0)
                {
                    double stock = double.Parse(dt.Rows[0]["qty"].ToString());
                    double already = 0;
                    for (int i = 0; i < lines.Rows.Count; i++)
                    {
                        if (lines.Rows[i].Cells[0].Value.ToString() == code)
                        {
                            already += double.Parse(lines.Rows[i].Cells[2].Value.ToString());
                        }
                    }
                    double freed = 0;
                    if (editingConvNo > 0 && oldRawQty.ContainsKey(code))
                    {
                        freed = oldRawQty[code];
                    }
                    double available = stock + freed - already;
                    if (q > available)
                    {
                        if (MessageBox.Show("NOT ENOUGH STOCK. AVAILABLE : " + available.ToString() + ". ADD ANYWAY?", "STOCK WARNING", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
                        {
                            rawqty.Focus();
                            return;
                        }
                    }
                }
                double unit = q > 0 ? amt / q : 0;
                lines.Rows.Add(code, nm, q.ToString("0.##"), unit.ToString("0.####"), amt.ToString("0.00"));
                gettotals();
                clearrawinputs();
                rawname.Focus();
            }
            catch (Exception ex)
            {
                cn.Close();
                MessageBox.Show(ex.Message);
            }
        }

        private void btnAddFin_Click(object sender, EventArgs e)
        {
            string nm = finname.Text.Trim();
            if (nm == string.Empty)
            {
                MessageBox.Show("PLEASE SELECT FINISHED ITEM");
                finname.Focus();
                return;
            }
            try
            {
                double q = 0, pr = 0, amt = 0;
                double.TryParse(finqty.Text, out q);
                double.TryParse(finprice.Text, out pr);
                if (!double.TryParse(finamt.Text, out amt))
                {
                    amt = q * pr;
                }
                if (amt <= 0 && q > 0)
                {
                    // no price given - absorb whatever raw cost is not yet assigned to a finished line
                    double remaining = gridtotal(lines) - gridtotal(flines);
                    if (remaining > 0)
                    {
                        amt = remaining;
                    }
                }
                if (q <= 0 && amt <= 0)
                {
                    MessageBox.Show("ENTER QTY AND PRICE, OR ENTER AN AMOUNT ONLY");
                    finqty.Focus();
                    return;
                }
                DataTable dt = getproduct(nm, "FINISHED");
                if (dt.Rows.Count < 1)
                {
                    MessageBox.Show("ITEM NOT FOUND IN FINISHED LIST. CREATE IT IN THE PRODUCT SCREEN AS FINISHED.");
                    finname.Focus();
                    return;
                }
                string code = dt.Rows[0]["pcode"].ToString();
                double unit = q > 0 ? amt / q : 0;
                flines.Rows.Add(code, nm, q.ToString("0.##"), unit.ToString("0.####"), amt.ToString("0.00"));
                gettotals();
                clearfininputs();
                finname.Focus();
            }
            catch (Exception ex)
            {
                cn.Close();
                MessageBox.Show(ex.Message);
            }
        }

        private void clearrawinputs()
        {
            loading = true;
            rawqty.Clear();
            rawprice.Clear();
            rawamt.Clear();
            this.rawname.SelectedIndex = -1;
            rawname.Text = string.Empty;
            rawinfo.Text = "STOCK : 0    PRICE : 0";
            loading = false;
        }

        private void clearfininputs()
        {
            loading = true;
            finqty.Clear();
            finprice.Clear();
            finamt.Clear();
            this.finname.SelectedIndex = -1;
            finname.Text = string.Empty;
            fininfo.Text = "STOCK : 0    PRICE : 0";
            loading = false;
        }

        private void btnRemoveRaw_Click(object sender, EventArgs e)
        {
            if (lines.SelectedRows.Count > 0)
            {
                lines.Rows.Remove(lines.SelectedRows[0]);
                gettotals();
            }
        }

        private void btnRemoveFin_Click(object sender, EventArgs e)
        {
            if (flines.SelectedRows.Count > 0)
            {
                flines.Rows.Remove(flines.SelectedRows[0]);
                gettotals();
            }
        }

        private void lines_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                btnRemoveRaw.PerformClick();
            }
        }

        private void flines_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                btnRemoveFin.PerformClick();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (lines.Rows.Count < 1)
            {
                MessageBox.Show("PLEASE ADD AT LEAST ONE RAW / COST LINE");
                return;
            }
            if (flines.Rows.Count < 1)
            {
                MessageBox.Show("PLEASE ADD AT LEAST ONE FINISHED LINE");
                return;
            }
            double rawT = gridtotal(lines);
            double finT = gridtotal(flines);
            if (Math.Abs(rawT - finT) > 0.5)
            {
                if (MessageBox.Show("RAW TOTAL " + rawT.ToString("#,#0.00") + " AND FINISHED TOTAL " + finT.ToString("#,#0.00") + " DO NOT MATCH.\nDIFFERENCE " + (rawT - finT).ToString("#,#0.00") + "\n\nSAVE ANYWAY?", "COST NOT BALANCED", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
                {
                    return;
                }
            }
            try
            {
                touched.Clear();
                cn.Open();
                SqlTransaction tr = cn.BeginTransaction();
                try
                {
                    long cno;
                    if (editingConvNo > 0)
                    {
                        cno = editingConvNo;
                        reversestock(cno, tr);
                        cm = new SqlCommand("delete from tblConversion where ConvNo = @ConvNo", cn, tr);
                        cm.Parameters.AddWithValue("@ConvNo", cno);
                        cm.ExecuteNonQuery();
                    }
                    else
                    {
                        cm = new SqlCommand("select ISNULL(MAX(ConvNo),0) + 1 from tblConversion", cn, tr);
                        cno = long.Parse(cm.ExecuteScalar().ToString());
                    }

                    saveside(lines, false, cno, tr);
                    saveside(flines, true, cno, tr);

                    tr.Commit();
                    cn.Close();
                    recalctouched();
                    MessageBox.Show("CONVERSION has been Successfully SAVED. ");
                    resetform();
                    LoadHistory();
                    LoadStock();
                }
                catch (Exception ex)
                {
                    tr.Rollback();
                    cn.Close();
                    MessageBox.Show(ex.Message);
                }
            }
            catch (Exception ex)
            {
                cn.Close();
                MessageBox.Show(ex.Message);
            }
        }

        private void saveside(DataGridView g, bool finishedside, long cno, SqlTransaction tr)
        {
            for (int i = 0; i < g.Rows.Count; i++)
            {
                double lqty = double.Parse(g.Rows[i].Cells[2].Value.ToString());
                double lprice = double.Parse(g.Rows[i].Cells[3].Value.ToString());
                double ltotal = double.Parse(g.Rows[i].Cells[4].Value.ToString());
                string code = g.Rows[i].Cells[0].Value.ToString();
                // a line with no quantity is a cash charge (milling, labour, cartage): cost only, never stock
                string side = finishedside ? "FIN" : (lqty <= 0 ? "EXP" : "RAW");

                cm = new SqlCommand("insert into tblConversion(ConvNo,Date,side,pcode,pname,qty,price,total,despr) values (@ConvNo,@Date,@side,@pcode,@pname,@qty,@price,@total,@despr)", cn, tr);
                cm.Parameters.AddWithValue("@ConvNo", cno);
                cm.Parameters.AddWithValue("@Date", date1.Value);
                cm.Parameters.AddWithValue("@side", side);
                cm.Parameters.AddWithValue("@pcode", code);
                cm.Parameters.AddWithValue("@pname", g.Rows[i].Cells[1].Value.ToString());
                cm.Parameters.AddWithValue("@qty", lqty);
                cm.Parameters.AddWithValue("@price", lprice);
                cm.Parameters.AddWithValue("@total", ltotal);
                cm.Parameters.AddWithValue("@despr", despr.Text);
                cm.ExecuteNonQuery();

                // amount-only lines (milling, wastage, expenses) carry no quantity, so they never touch stock
                if (lqty <= 0)
                {
                    continue;
                }
                if (!finishedside)
                {
                    cm = new SqlCommand("Update tblProduct set qty = ISNULL(qty,0) - @qty where pcode = @pcode", cn, tr);
                    cm.Parameters.AddWithValue("@qty", lqty);
                    cm.Parameters.AddWithValue("@pcode", code);
                    cm.ExecuteNonQuery();
                    touched[code] = true;
                }
                else
                {
                    // only the quantity moves here - Costing.Recalc sets cprice from full history after the commit
                    cm = new SqlCommand("Update tblProduct set qty = ISNULL(qty,0) + @qty where pcode = @pcode", cn, tr);
                    cm.Parameters.AddWithValue("@qty", lqty);
                    cm.Parameters.AddWithValue("@pcode", code);
                    cm.ExecuteNonQuery();
                }
                touched[code] = true;
            }
        }

        private void reversestock(long cno, SqlTransaction tr)
        {
            cm = new SqlCommand("select side,pcode,qty from tblConversion where ConvNo = @ConvNo", cn, tr);
            cm.Parameters.AddWithValue("@ConvNo", cno);
            SqlDataAdapter da = new SqlDataAdapter(cm);
            DataTable dt = new DataTable();
            da.Fill(dt);
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                double q = double.Parse(dt.Rows[i]["qty"].ToString());
                if (q <= 0)
                {
                    continue;
                }
                if (dt.Rows[i]["side"].ToString() != "FIN")
                {
                    cm = new SqlCommand("Update tblProduct set qty = ISNULL(qty,0) + @q where pcode = @p", cn, tr);
                }
                else
                {
                    cm = new SqlCommand("Update tblProduct set qty = ISNULL(qty,0) - @q where pcode = @p", cn, tr);
                }
                cm.Parameters.AddWithValue("@q", q);
                cm.Parameters.AddWithValue("@p", dt.Rows[i]["pcode"].ToString());
                cm.ExecuteNonQuery();
                touched[dt.Rows[i]["pcode"].ToString()] = true;
            }
        }

        public void resetform()
        {
            editingConvNo = 0;
            oldRawQty.Clear();
            editlabel.Text = "";
            clearrawinputs();
            clearfininputs();
            despr.Clear();
            lines.Rows.Clear();
            flines.Rows.Clear();
            date1.Value = DateTime.Now;
            gettotals();
            getconvno();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            resetform();
            rawname.Focus();
        }

        public void LoadHistory()
        {
            try
            {
                history.Rows.Clear();
                cn.Open();
                if (searchconv.Text.Trim() == string.Empty)
                {
                    cm = new SqlCommand("select ConvNo,Date,side,pname,qty,price,total from tblConversion order by ConvNo desc, side asc, id", cn);
                }
                else
                {
                    cm = new SqlCommand("select ConvNo,Date,side,pname,qty,price,total from tblConversion where ConvNo = @ConvNo order by side asc, id", cn);
                    cm.Parameters.AddWithValue("@ConvNo", long.Parse(searchconv.Text.Trim()));
                }
                dr = cm.ExecuteReader();
                while (dr.Read())
                {
                    string s = dr["side"].ToString();
                    string side = s == "RAW" ? "USED" : (s == "EXP" ? "CHARGE" : "MADE");
                    history.Rows.Add(dr["ConvNo"].ToString(), DateTime.Parse(dr["Date"].ToString()).ToString("dd/MM/yyyy"), side, dr["pname"].ToString(), dr["qty"].ToString(), dr["price"].ToString(), dr["total"].ToString());
                }
                dr.Close();
                cn.Close();
            }
            catch (Exception ex)
            {
                cn.Close();
                MessageBox.Show(ex.Message);
            }
        }

        public void LoadStock()
        {
            try
            {
                stockgrid.Rows.Clear();
                cn.Open();
                cm = new SqlCommand("select pname, ptype, ISNULL(qty,0) as qty, ISNULL(cprice,0) as cprice from tblProduct order by ptype desc, pname", cn);
                dr = cm.ExecuteReader();
                while (dr.Read())
                {
                    stockgrid.Rows.Add(dr["pname"].ToString(), dr["ptype"].ToString(), dr["qty"].ToString(), dr["cprice"].ToString());
                }
                dr.Close();
                cn.Close();
            }
            catch (Exception ex)
            {
                cn.Close();
                MessageBox.Show(ex.Message);
            }
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            LoadHistory();
        }

        private string pickedconvno()
        {
            string c = searchconv.Text.Trim();
            if (c == string.Empty && history.SelectedRows.Count > 0)
            {
                c = history.SelectedRows[0].Cells[0].Value.ToString();
            }
            return c;
        }

        private void history_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                searchconv.Text = history.Rows[e.RowIndex].Cells[0].Value.ToString();
                btnEdit.PerformClick();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            string c = pickedconvno();
            if (c == string.Empty)
            {
                MessageBox.Show("PLEASE ENTER OR SELECT A CONV NO");
                return;
            }
            try
            {
                long cno = long.Parse(c);
                cn.Open();
                cm = new SqlCommand("select Date,side,pcode,pname,qty,price,total,despr from tblConversion where ConvNo = @ConvNo order by side asc, id", cn);
                cm.Parameters.AddWithValue("@ConvNo", cno);
                SqlDataAdapter da = new SqlDataAdapter(cm);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cn.Close();
                if (dt.Rows.Count < 1)
                {
                    MessageBox.Show("CONVERSION NOT FOUND");
                    return;
                }
                lines.Rows.Clear();
                flines.Rows.Clear();
                oldRawQty.Clear();
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    string code = dt.Rows[i]["pcode"].ToString();
                    double q = double.Parse(dt.Rows[i]["qty"].ToString());
                    object[] row = new object[] { code, dt.Rows[i]["pname"].ToString(), q.ToString("0.##"), double.Parse(dt.Rows[i]["price"].ToString()).ToString("0.####"), double.Parse(dt.Rows[i]["total"].ToString()).ToString("0.00") };
                    if (dt.Rows[i]["side"].ToString() != "FIN")
                    {
                        lines.Rows.Add(row);
                        if (oldRawQty.ContainsKey(code))
                        {
                            oldRawQty[code] += q;
                        }
                        else
                        {
                            oldRawQty[code] = q;
                        }
                    }
                    else
                    {
                        flines.Rows.Add(row);
                    }
                }
                date1.Value = DateTime.Parse(dt.Rows[0]["Date"].ToString());
                despr.Text = dt.Rows[0]["despr"].ToString();
                editingConvNo = cno;
                convno.Text = cno.ToString();
                editlabel.Text = "EDITING CONVERSION # " + cno + "  -  SAVE WILL REPLACE IT";
                gettotals();
            }
            catch (Exception ex)
            {
                cn.Close();
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            string c = pickedconvno();
            if (c == string.Empty)
            {
                MessageBox.Show("PLEASE ENTER OR SELECT A CONV NO");
                return;
            }
            if (MessageBox.Show("Are you sure you want to DELETE THIS CONVERSION?", "DELETE CONVERSION", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    long cno = long.Parse(c);
                    touched.Clear();
                    cn.Open();
                    SqlTransaction tr = cn.BeginTransaction();
                    try
                    {
                        cm = new SqlCommand("select count(*) from tblConversion where ConvNo = @ConvNo", cn, tr);
                        cm.Parameters.AddWithValue("@ConvNo", cno);
                        if (long.Parse(cm.ExecuteScalar().ToString()) < 1)
                        {
                            tr.Rollback();
                            cn.Close();
                            MessageBox.Show("CONVERSION NOT FOUND");
                            return;
                        }
                        reversestock(cno, tr);
                        cm = new SqlCommand("delete from tblConversion where ConvNo = @ConvNo", cn, tr);
                        cm.Parameters.AddWithValue("@ConvNo", cno);
                        cm.ExecuteNonQuery();

                        tr.Commit();
                        cn.Close();
                        recalctouched();
                        MessageBox.Show("CONVERSION has been Successfully DELETED. ");
                        searchconv.Clear();
                        resetform();
                        LoadHistory();
                        LoadStock();
                    }
                    catch (Exception ex)
                    {
                        tr.Rollback();
                        cn.Close();
                        MessageBox.Show(ex.Message);
                    }
                }
                catch (Exception ex)
                {
                    cn.Close();
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void recalctouched()
        {
            foreach (string code in touched.Keys)
            {
                Costing.Recalc(code);
            }
            touched.Clear();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }
    }
}
