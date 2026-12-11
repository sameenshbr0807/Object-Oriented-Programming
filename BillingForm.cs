using DesktopAppProject1.Appointment;
using DesktopAppProject1.Billing;
using DesktopAppProject1.Doctor;
using DesktopAppProject1.Patient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DesktopApplicationProject_OOP
{
    public partial class BillingForm : Form
    {
        private BillingService _service;
        private PatientService _patientService;
        private AppointmentService _appointmentService;
        private List<PatientModel> patientsList;
        private List<AppointmentModel> appointmentList;
        public BillingForm()
        {
            InitializeComponent();
            _service = new BillingService();
            _patientService = new PatientService();
            _appointmentService = new AppointmentService();
            LoadPatients();
            LoadAppointments();
            LoadPaymentStatus();
        }
        private void LoadPatients()
        {
            cmbPatient.Items.Clear();
            patientsList = _patientService.GetAllPatients();
            foreach (PatientModel patient in patientsList)
            {
                cmbPatient.Items.Add(patient.GetPatientName());
            }

        }
        private void LoadAppointments()
        {
            cmbAppointment.Items.Clear();
            appointmentList = _appointmentService.GetAllAppointments();
            foreach (AppointmentModel appointment in appointmentList)
            {
                cmbAppointment.Items.Add("Appointment ID: " + appointment.GetAppointmentID());
            }
        }
        private void LoadPaymentStatus()
        {
            cmbPaymentStatus.Items.Clear();
            cmbPaymentStatus.Items.Add("Paid");
            cmbPaymentStatus.Items.Add("Pending");
            cmbPaymentStatus.Items.Add("Unpaid");
            cmbPaymentStatus.SelectedIndex = 0;
        }
        private int GetSelectedPatientID()
        {
            int index = cmbPatient.SelectedIndex;
            if (index >= 0)
            {
                return patientsList[index].GetPatientID();
            }
            return -1;
        }
        private int GetSelectedAppointmentID()
        {
            int index = cmbAppointment.SelectedIndex;
            if (index >= 0)
            {
                return appointmentList[index].GetAppointmentID();
            }
            return -1;
        }
        private void LoadBills()
        {
            dgvBills.Rows.Clear();

            List<BillingModel> bills = _service.GetAllBills();

            foreach (BillingModel bill in bills)
            {
                dgvBills.Rows.Add(
                    bill.GetBillID(),
                    bill.GetPatientID(),
                    bill.GetAppointmentID(),
                    bill.GetBillDate().ToShortDateString(),
                    bill.GetTotalAmount(),
                    bill.GetPaymentStatus()
                );
            }
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            if (GetSelectedPatientID() == -1 ||
                GetSelectedAppointmentID() == -1 ||
                string.IsNullOrWhiteSpace(txtTotalAmount.Text))
            {
                MessageBox.Show("Please fill all fields.");
                return;
            }

            decimal amount;

            if (!decimal.TryParse(txtTotalAmount.Text, out amount) || amount <= 0)
            {
                MessageBox.Show("Please enter a valid amount.");
                return;
            }

            BillingModel bill = new BillingModel();

            bill.SetPatientID(GetSelectedPatientID());
            bill.SetAppointmentID(GetSelectedAppointmentID());
            bill.SetBillDate(dtpBillDate.Value);
            bill.SetTotalAmount(amount);
            bill.SetPaymentStatus(cmbPaymentStatus.Text);

            _service.AddBill(bill);

            LoadBills();

            MessageBox.Show("Bill generated successfully!");
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            LoadBills();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            int billID;
            if (!int.TryParse(txtBillID.Text, out billID))
            {
                MessageBox.Show("Please select a bill first.");
                return;
            }
            if (GetSelectedPatientID() == -1 || GetSelectedAppointmentID() == -1)
            {
                MessageBox.Show("Please select Patient and Appointment.");
                return;
            }
            decimal amount;
            if (!decimal.TryParse(txtTotalAmount.Text, out amount) || amount <= 0)
            {
                MessageBox.Show("Please enter a Valid amount.");
                return;
            }
            BillingModel bill = new BillingModel();
            bill.SetBillID(billID);
            bill.SetPatientID(GetSelectedPatientID());
            bill.SetAppointmentID(GetSelectedAppointmentID());
            bill.SetBillDate(dtpBillDate.Value);
            bill.SetTotalAmount(amount);
            bill.SetPaymentStatus(cmbPaymentStatus.Text);
            _service.UpdateBill(bill);
            LoadBills();
            MessageBox.Show("Bill updated successfully!");
        }

        private void dgvBills_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvBills.Rows[e.RowIndex];
                txtBillID.Text = row.Cells["BillID"].Value.ToString();
                int patientID = Convert.ToInt32(row.Cells["PatientID"].Value);
                int appointmentID = Convert.ToInt32(row.Cells["AppointmentID"].Value);
                cmbPatient.SelectedIndex = patientsList.FindIndex(p => p.GetPatientID() == patientID);
                cmbAppointment.SelectedIndex = appointmentList.FindIndex(a => a.GetAppointmentID() == appointmentID);
                dtpBillDate.Value = Convert.ToDateTime(row.Cells["BillDate"].Value);
                txtTotalAmount.Text = row.Cells["TotalAmount"].Value.ToString();
                cmbPaymentStatus.Text = row.Cells["PaymentStatus"].Value.ToString();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int billID;
            if (!int.TryParse(txtBillID.Text, out billID))
            {
                MessageBox.Show("Please Select a bill first");
                return;
            }
            DialogResult result = MessageBox.Show("Are you sure you want to delete this bill?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                BillingModel bill = new BillingModel();
                bill.SetBillID(billID);
                _service.DeleteBill(bill);
                LoadBills();
                MessageBox.Show("Bill deleted successfully!");
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            int billID;
            if (!int.TryParse(txtSearchBillID.Text, out billID))
            {
                MessageBox.Show("Please enter a valid bill ID.");
                return;
            }
            BillingModel bill = _service.GetBillById(billID);
            if (bill == null)
            {
                MessageBox.Show("Bill not found!");
                return;
            }
            else
            {
                dgvBills.Rows.Clear();
                dgvBills.Rows.Add(bill.GetBillID(),
                    bill.GetPatientID(),
                    bill.GetAppointmentID(),
                    bill.GetBillDate().ToShortDateString(),
                    bill.GetTotalAmount(),
                    bill.GetPaymentStatus());
                MessageBox.Show("Bill Found!");
            }
            
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtBillID.Clear();
            txtSearchBillID.Clear();
            cmbPatient.SelectedIndex = -1;
            cmbAppointment.SelectedIndex = -1;
            dtpBillDate.Value = DateTime.Now;
            txtTotalAmount.Clear();
            cmbPaymentStatus.SelectedIndex = 0;
            dgvBills.ClearSelection();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
