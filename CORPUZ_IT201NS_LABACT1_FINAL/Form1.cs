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
    public partial class btn_RegVehicle : Form
    {
        Dictionary<string, bool> parkingSlots = new Dictionary<string, bool>();
        ParkingDetails currentVehicle;
        bool feeCalculated = false;
        public btn_RegVehicle()
        {
            InitializeComponent();
            InitializeSlots();
            LoadVehicleTypes();
            LoadDiscounts();
        }

        

        private void InitializeSlots()
        {
            string[] slots = { "A1","A2","A3","A4","B1","B2","B3","B4",
                           "C1","C2","C3","C4","D1","D2","D3","D4",
                           "E1","E2","E3","E4" };

            foreach (string s in slots)
                parkingSlots[s] = true;
        }

        private void LoadVehicleTypes()
        {
            cbxVehicleType.Items.Add("Car");
            cbxVehicleType.Items.Add("Motorcycle");
            cbxVehicleType.Items.Add("Van");
        }

        private void LoadDiscounts()
        {
            cbxDiscount.Items.Add("None");
            cbxDiscount.Items.Add("Senior Citizen");
            cbxDiscount.Items.Add("Employee");
            cbxDiscount.SelectedIndex = 0;
        }

        private void SetSlotColor(string slot, Color color)
        {
            SetColorRecursive(this, slot, color);
        }

        private void SetColorRecursive(Control parent, string slot, Color color)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is Button && c.Name.Contains(slot))
                {
                    c.BackColor = color;
                    return;
                }

                if (c.HasChildren)
                {
                    SetColorRecursive(c, slot, color);
                }
            }
        }

        private void SetSlotText(string slot, string text)
        {
            SetTextRecursive(this, slot, text);
        }

        private void SetTextRecursive(Control parent, string slot, string text)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is Button && c.Name.Contains(slot))
                {
                    c.Text = text;
                    return;
                }

                if (c.HasChildren)
                {
                    SetTextRecursive(c, slot, text);
                }
            }
        }


        private void ResetSlot(string slot)
        {
            ResetSlotRecursive(this, slot);
        }


        private void ResetSlotRecursive(Control parent, string slot)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is Button && c.Name.Contains(slot))
                {
                    c.BackColor = Color.LightGreen;
                    c.Text = slot;
                    parkingSlots[slot] = true;
                    return;
                }

                if (c.HasChildren)
                {
                    ResetSlotRecursive(c, slot);
                }
            }
        }

        private void SlotButton_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn == null) return;

            string slot = btn.Name.Replace("btn", "");

            if (btn.BackColor != Color.Red)
            {
                MessageBox.Show("This slot is not occupied.");
                return;
            }

            DialogResult result = MessageBox.Show(
                $"Are you sure you want to clear slot {slot}?",
                "Confirm",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result == DialogResult.Yes)
            {
                ResetSlot(slot);
            }
        }



        private void btn_RegVehicle_Load(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {

        }

        private void button8_Click(object sender, EventArgs e)
        {

        }

        private void button9_Click(object sender, EventArgs e)
        {

        }

        private void button10_Click(object sender, EventArgs e)
        {

        }

        private void button11_Click(object sender, EventArgs e)
        {

        }

        private void button12_Click(object sender, EventArgs e)
        {

        }

        private void btnRegVehicle_Click(object sender, EventArgs e)
        {
            string plate = txtPlateNum.Text;
            string type = cbxVehicleType.Text;
            int hours = int.Parse(txtHoursParked.Text);
            string slot = txtAssignedSlot.Text;

            if (!parkingSlots.ContainsKey(slot))
            {
                MessageBox.Show("Invalid slot.");
                return;
            }

            if (parkingSlots[slot] == false)
            {
                MessageBox.Show("Slot is already occupied.");
                return;
            }

            currentVehicle = new ParkingDetails(plate, type, hours, slot);
            parkingSlots[slot] = false;

            SetSlotColor(slot, Color.Red);
            SetSlotText(slot, plate);

            double overtime = currentVehicle.ComputeOvertimeFee();

            lblPlateNum.Text = plate;
            lblVehicleInfo.Text = type;
            lblDuration.Text = $"{hours} hrs";
            lblSlot.Text = slot;
            lblOvertimeFee.Text = $"₱ {overtime}";

            MessageBox.Show("Vehicle registered successfully!");

            feeCalculated = false;
            lblFinalTotal.Text = "₱ 0";
            cbxDiscount.SelectedIndex = 0;

        }

        private void btnCalcFee_Click(object sender, EventArgs e)
        {
            
            if (currentVehicle == null)
            {
                MessageBox.Show("Register a vehicle first.");
                return;
            }

            double fee = currentVehicle.ComputeStandardfee();
            double service = currentVehicle.ComputeServiceCharge();
            double total = currentVehicle.ComputeParkingFee();

           
            lblStandardFee.Text = $"₱ {fee}";
            lblServiceCharge.Text = $"₱ {service}";
            lblTotal.Text = $"₱ {total}";

            lblFinalTotal.Text = $"₱ {total}";

            feeCalculated = true;
        }

        private void cbxDiscount_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (currentVehicle == null)
            {
                cbxDiscount.SelectedIndex = 0;
                return;
            }

            if (cbxDiscount.Text == "None")
                return;

            if (!feeCalculated)
            {
                MessageBox.Show("Calculate fee first.");
                cbxDiscount.SelectedIndex = 0;
                return;
            }

            double total = currentVehicle.ComputeParkingFee();
            double discountedTotal = currentVehicle.ApplyDiscount(total, cbxDiscount.Text);

            lblFinalTotal.Text = $"₱ {discountedTotal}";
        }

        private void btnProcess_Click(object sender, EventArgs e)
        {
            if (txtPayAmount.Text == "")
            {
                MessageBox.Show("Ensure Payment");
                return;
            }
            double total = double.Parse(lblTotal.Text.Replace("₱", ""));
            double discountedTotal = currentVehicle.ApplyDiscount(total, cbxDiscount.Text);
            double pay = double.Parse(txtPayAmount.Text);

            lblFinalTotal.Text = $"₱ {discountedTotal}";

            if (pay < discountedTotal)
            {
                MessageBox.Show("Insufficient payment.");
                return;
            }

            double change = pay - discountedTotal;
            lblChange.Text = $"₱ {change}";

            lbxSummary.Items.Clear();
            lbxSummary.Items.Add("=== PARKING RECEIPT ===");
            lbxSummary.Items.Add($"Plate Number: {currentVehicle.PlateNumber}");
            lbxSummary.Items.Add($"Vehicle Type: {currentVehicle.VehicleType}");
            lbxSummary.Items.Add($"Hours Parked: {currentVehicle.HoursParked}");
            lbxSummary.Items.Add($"Slot: {currentVehicle.SlotNumber}");
            lbxSummary.Items.Add($"Total Fee: ₱ {discountedTotal}");
            lbxSummary.Items.Add($"Payment: ₱ {pay}");
            lbxSummary.Items.Add($"Change: ₱ {change}");
            lbxSummary.Items.Add("========================");
        }

        private void lblFinalTotal_Click(object sender, EventArgs e)
        {

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtPlateNum.Clear();
            txtHoursParked.Clear();
            txtAssignedSlot.Clear();
            txtPayAmount.Clear();

            lblPlateNum.Text = "00000";
            lblVehicleInfo.Text = "N/A";
            lblDuration.Text = "0 hrs";
            lblSlot.Text = "N/A";
            lblOvertimeFee.Text =  "₱ 0";
            lblStandardFee.Text = "₱ 0";
            lblServiceCharge.Text = "₱ 0";
            lblTotal.Text = "₱ 0";
            lblChange.Text = "₱ 0";

            lbxSummary.Items.Clear();
            currentVehicle = null;

            feeCalculated = false;
            lblFinalTotal.Text = "₱ 0";
            cbxDiscount.SelectedIndex = 0;
        }

        private void btnA1_Click(object sender, EventArgs e)
        { }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            ParkingReceipt receipt = new ParkingReceipt(lbxSummary.Items);
            receipt.ShowDialog();
        }
    }
}

