using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ScottishGlen_Asset_Tracker
{
    public partial class EditHardwareAsset : Form
    {
        public EditHardwareAsset(int assetID)
        {
            InitializeComponent();
        }




        private void btnCancel_Click(object sender, EventArgs e)
        {
            txtPurchaseDate.Text = string.Empty;
            txtAdditionalNotes.Text = string.Empty;
            cmbEmployee.SelectedIndex = -1;

            MessageBox.Show("Asset edit cancelled.", "Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Hide();

            HardwareAssets hardwareAssets = new HardwareAssets();
            hardwareAssets.Show();
        }
    }
}
