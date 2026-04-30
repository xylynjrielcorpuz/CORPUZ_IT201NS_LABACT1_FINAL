using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CORPUZ_IT201NS_LABACT1_FINAL
{
    public partial class ParkingReceipt : Form
    {
        public ParkingReceipt(ListBox.ObjectCollection items)
        {
            InitializeComponent();
            foreach (var item in items)
            {
                lbxReceipt.Items.Add(item);
            }
        }

        private void ParkingReceipt_Load(object sender, EventArgs e)
        {

        }
    }
}
