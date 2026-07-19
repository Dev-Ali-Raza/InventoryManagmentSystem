using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace OilShop
{
    // Cost price is never nudged up or down by a single voucher. It is always recomputed from the
    // product's whole history, so deleting or re-entering a bill can never leave the cost doubled or drifted.
    static class Costing
    {
        const string EVENTS = @"select Date, qty, ISNULL(Total, qty*price) as val, 1 as inflow from tblPurchase where pcode = @pcode
            union all select Date, qty, 0, 0 from tblSale where pcode = @pcode
            union all select Date, qty, total, 1 from tblConversion where pcode = @pcode and side = 'FIN'
            union all select Date, qty, 0, 0 from tblConversion where pcode = @pcode and side = 'RAW'
            order by Date, inflow desc";

        private static double num(object o)
        {
            if (o == null || o == DBNull.Value)
            {
                return 0;
            }
            double d;
            double.TryParse(o.ToString(), out d);
            return d;
        }

        public static void Recalc(string pcode)
        {
            if (pcode == null || pcode.Trim() == string.Empty)
            {
                return;
            }
            SqlConnection cn = new SqlConnection(new DBconnection().MyConnection());
            try
            {
                cn.Open();
                SqlCommand cm = new SqlCommand(EVENTS, cn);
                cm.Parameters.AddWithValue("@pcode", pcode);
                DataTable dt = new DataTable();
                new SqlDataAdapter(cm).Fill(dt);

                double onhand = 0, avg = 0;
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    double q = num(dt.Rows[i]["qty"]);
                    if (q <= 0)
                    {
                        continue;
                    }
                    if (num(dt.Rows[i]["inflow"]) == 1)
                    {
                        // issuing stock never moves a weighted average, so only receipts change the cost
                        double have = onhand > 0 ? onhand : 0;
                        avg = ((have * avg) + num(dt.Rows[i]["val"])) / (have + q);
                        onhand += q;
                    }
                    else
                    {
                        onhand -= q;
                    }
                }

                cm = new SqlCommand("update tblProduct set cprice = @c where pcode = @p", cn);
                cm.Parameters.AddWithValue("@c", Math.Round(avg, 4));
                cm.Parameters.AddWithValue("@p", pcode);
                cm.ExecuteNonQuery();
                cn.Close();
            }
            catch
            {
                cn.Close();
                throw;
            }
        }

        public static void RecalcAll()
        {
            List<string> codes = new List<string>();
            SqlConnection cn = new SqlConnection(new DBconnection().MyConnection());
            try
            {
                cn.Open();
                SqlCommand cm = new SqlCommand("select pcode from tblProduct", cn);
                SqlDataReader dr = cm.ExecuteReader();
                while (dr.Read())
                {
                    codes.Add(dr["pcode"].ToString());
                }
                dr.Close();
                cn.Close();
            }
            catch
            {
                cn.Close();
                throw;
            }
            for (int i = 0; i < codes.Count; i++)
            {
                Recalc(codes[i]);
            }
        }
    }
}
