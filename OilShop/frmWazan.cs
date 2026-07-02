using System;
using System.Windows.Forms;

namespace OilShop
{
    public partial class frmWazan : Form
    {
        public frmWazan()
        {
            InitializeComponent();
        }

        // Pre-load the boxes from the caller's current values.
        public void SetValues(string band, string bill, string bakaya, string matti, string bardana, string remarks)
        {
            tbBand.Text = band;
            tbBill.Text = bill;
            tbMatti.Text = matti;
            tbBardana.Text = bardana;
            tbRemarks.Text = remarks;
            ComputeBakaya();   // Bakaya is derived, not stored-back
        }

        // Bakaya = Band Wazan Wasul - Bill Wazan Wasul (read-only, auto-calculated)
        private void ComputeBakaya()
        {
            double band, bill;
            bool okBand = double.TryParse(tbBand.Text, out band);
            bool okBill = double.TryParse(tbBill.Text, out bill);
            if (okBand && okBill)
                tbBakaya.Text = (band - bill).ToString("0.###");
            else
                tbBakaya.Text = "";
        }

        private void tb_ComputeBakaya(object sender, EventArgs e)
        {
            ComputeBakaya();
        }

        private void btnSaveWazan_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancelWazan_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
