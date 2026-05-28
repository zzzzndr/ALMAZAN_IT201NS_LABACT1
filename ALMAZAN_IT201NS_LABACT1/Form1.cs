using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ALMAZAN_IT201NS_LABACT1
{
    public partial class Form1 : Form
    {
        private System.Collections.Generic.Dictionary<string, Button> slotButtons = new System.Collections.Generic.Dictionary<string, Button>();
        private System.Collections.Generic.Dictionary<string, bool> slotStatus = new System.Collections.Generic.Dictionary<string, bool>();

        public Form1()
        {
            InitializeComponent();
        }

        private void txtPay_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            char row = 'A';
            int xStart = 20, yStart = 30;

            for (int i = 0; i < 7; i++)
            {
                for (int j = 1; j <= 5; j++)
                {
                    string slotName = row + j.ToString();

                    Button btn = new Button();
                    btn.Text = slotName;
                    btn.Width = 50;
                    btn.Height = 40;
                    btn.Left = xStart + (j - 1) * 60;
                    btn.Top = yStart + i * 50;

                    btn.BackColor = Color.DarkSeaGreen;
                    btn.Click += Slot_Click;

                    grpParking.Controls.Add(btn);

                    slotButtons[slotName] = btn;
                    slotStatus[slotName] = false;
                }
                row++;
            }
        }

        private void Slot_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            txtSlot.Text = btn.Text;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPlate.Text))
            {
                MessageBox.Show("Please enter plate number");
                return;
            }

            if (cmbType.SelectedIndex < 0)
            {
                MessageBox.Show("Please select vehicle type");
                return;
            }

            if (!int.TryParse(txtHours.Text, out int hours) || hours <= 0)
            {
                MessageBox.Show("Please enter a valid number of hours");
                return;
            }

            string slot = txtSlot.Text;
            if (string.IsNullOrWhiteSpace(slot) || !slotStatus.ContainsKey(slot))
            {
                MessageBox.Show("Invalid slot");
                return;
            }

            if (slotStatus[slot])
            {
                MessageBox.Show("Slot already occupied!");
                return;
            }

            double overtime;
            double fee = ComputeFee(cmbType.Text, hours, out overtime);

            double service = 20;
            double total = fee + service;

            lblPlateDisplay.Text = txtPlate.Text;
            lblVehicleDisplay.Text = cmbType.Text;
            lblDurationDisplay.Text = hours + " hrs";
            lblSlotDisplay.Text = slot;
            lblOvertime.Text = "₱" + overtime.ToString("0.00");

            lblStandardFee.Text = "₱" + fee.ToString("0.00");
            lblServiceCharge.Text = "₱20.00";
            lblTotal.Text = "₱" + total.ToString("0.00");

            slotStatus[slot] = true;
            slotButtons[slot].BackColor = Color.Red;
            slotButtons[slot].Text = txtPlate.Text;

            MessageBox.Show("Vehicle Registered!");
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            string slot = txtSlot.Text;

            if (!slotStatus.ContainsKey(slot)) return;

            slotStatus[slot] = false;

            slotButtons[slot].BackColor = Color.LimeGreen;
            slotButtons[slot].Text = slot;
        }

        double ComputeFee(string type, int hours, out double overtime)
        {
            double rate = 0;
            overtime = 0;

            if (type == "Car") rate = 50;
            else if (type == "Motorcycle") rate = 30;
            else if (type == "Van") rate = 70;

            double baseFee = rate * hours;

            if (hours > 8)
            {
                overtime = (hours - 8) * 10;
            }

            return baseFee + overtime;
        }

        private void btnProcess_Click(object sender, EventArgs e)
        {
            double total = double.Parse(lblTotal.Text.Replace("₱", ""));
            double pay = double.Parse(txtPay.Text);

            if (cmbDiscount.Text == "Employee" || cmbDiscount.Text == "Senior")
            {
                total *= 0.8;
            }

            double change = pay - total;

            txtChange.Text = change.ToString();
        }

        private void btnReceipt_Click(object sender, EventArgs e)
        {
            label15.Text = ($"SMART PARKING RECEIPT\n\nPlate: {txtPlate.Text}\nVehicle: {cmbType.Text}\nHours: {txtHours.Text}\nSlot: {txtSlot.Text}\nTotal: {lblTotal.Text}");
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtPlate.Clear();
            txtHours.Clear();
            txtSlot.Clear();
            txtPay.Clear();
            txtChange.Clear();

            cmbType.SelectedIndex = -1;
            cmbDiscount.SelectedIndex = -1;

            lblPlateDisplay.Text = ("");
            lblVehicleDisplay.Text = ("");
            lblDurationDisplay.Text = ("");
            lblSlotDisplay.Text = ("");
            lblOvertime.Text = ("");

            lblStandardFee.Text = ("");
            lblServiceCharge.Text = ("");
            lblTotal.Text = ("");

            label15.Text = ("");
        }

        private void grpParking_Enter(object sender, EventArgs e)
        {

        }
    }
}
