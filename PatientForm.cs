using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DesktopAppProject1.Patient;

namespace DesktopApplicationProject_OOP
{
    public partial class PatientForm : Form
    {
        private PatientService _service;
        public PatientForm()
        {
            InitializeComponent();
            _service = new PatientService();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                int patientID;

                if (!int.TryParse(txtPatientID.Text, out patientID))
                {
                    MessageBox.Show("Please select a patient first.");
                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Are you sure you want to delete this patient?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    PatientModel patient = new PatientModel();

                    patient.SetPatientID(patientID);

                    _service.DeletePatient(patient);

                    MessageBox.Show("Patient Deleted Successfully!");

                    List<PatientModel> patients = _service.GetAllPatients();

                    dvgPatients.Rows.Clear();

                    foreach (PatientModel p in patients)
                    {
                        dvgPatients.Rows.Add(
                            p.GetPatientID(),
                            p.GetPatientName(),
                            p.GetAge(),
                            p.GetGender(),
                            p.GetPhone(),
                            p.GetAddress()
                        );
                    }

                    txtPatientID.Clear();
                    txtPatientName.Clear();
                    txtAge.Clear();
                    cmbGender.SelectedIndex = -1;
                    txtPhone.Clear();
                    txtAddress.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void lblAge_Click(object sender, EventArgs e)
        {

        }

        private void txtPhone_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnView_Click(object sender, EventArgs e)
        {
            List<PatientModel> patients = _service.GetAllPatients();

            dvgPatients.Rows.Clear();

            foreach (PatientModel patient in patients)
            {
                dvgPatients.Rows.Add(
                    patient.GetPatientID(),
                    patient.GetPatientName(),
                    patient.GetAge(),
                    patient.GetGender(),
                    patient.GetPhone(),
                    patient.GetAddress()
                );
            }

            if (patients.Count > 0)
            {
                MessageBox.Show("Patients Loaded Successfully!");
            }
            else
            {
                MessageBox.Show("No Patients Found!");
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                PatientModel patient = new PatientModel();

                patient.SetPatientName(txtPatientName.Text);
                int age;
                if (!int.TryParse(txtAge.Text.Trim(), out age) || age <= 0)
                {
                    MessageBox.Show("Please enter a valid age.");
                    txtAge.Focus();
                    return;
                }

                patient.SetAge(age);
                patient.SetGender(cmbGender.Text);
                patient.SetPhone(txtPhone.Text);
                patient.SetAddress(txtAddress.Text);

                _service.AddPatient(patient);

                MessageBox.Show("Patient Added Successfully!");

                txtPatientName.Clear();
                txtAge.Clear();
                cmbGender.SelectedIndex = -1;
                txtPhone.Clear();
                txtAddress.Clear();

                List<PatientModel> patients = _service.GetAllPatients();

                dvgPatients.Rows.Clear();

                foreach (PatientModel p in patients)
                {
                    dvgPatients.Rows.Add(
                        p.GetPatientID(),
                        p.GetPatientName(),
                        p.GetAge(),
                        p.GetGender(),
                        p.GetPhone(),
                        p.GetAddress()
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void cmbGender_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dvgPatients_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dvgPatients.Rows[e.RowIndex];

                txtPatientID.Text = Convert.ToString(row.Cells[0].Value);
                txtPatientName.Text = Convert.ToString(row.Cells[1].Value);
                txtAge.Text = Convert.ToString(row.Cells[2].Value);
                cmbGender.Text = Convert.ToString(row.Cells[3].Value);
                txtPhone.Text = Convert.ToString(row.Cells[4].Value);
                txtAddress.Text = Convert.ToString(row.Cells[5].Value);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                int patientID;
                int age;

                if (!int.TryParse(txtPatientID.Text, out patientID))
                {
                    MessageBox.Show("Please select a patient first.");
                    return;
                }

                if (txtPatientName.Text.Trim() == "")
                {
                    MessageBox.Show("Please enter patient name.");
                    return;
                }

                if (!int.TryParse(txtAge.Text, out age) || age <= 0)
                {
                    MessageBox.Show("Please enter a valid age.");
                    return;
                }

                PatientModel patient = new PatientModel();

                patient.SetPatientID(patientID);
                patient.SetPatientName(txtPatientName.Text);
                patient.SetAge(age);
                patient.SetGender(cmbGender.Text);
                patient.SetPhone(txtPhone.Text);
                patient.SetAddress(txtAddress.Text);

                _service.UpdatePatient(patient);

                MessageBox.Show("Patient Updated Successfully!");

                List<PatientModel> patients = _service.GetAllPatients();

                dvgPatients.Rows.Clear();

                foreach (PatientModel p in patients)
                {
                    dvgPatients.Rows.Add(
                        p.GetPatientID(),
                        p.GetPatientName(),
                        p.GetAge(),
                        p.GetGender(),
                        p.GetPhone(),
                        p.GetAddress()
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchName = txtPatientName.Text.Trim();

            if (searchName == "")
            {
                MessageBox.Show("Please enter patient name.");
                txtPatientName.Focus();
                return;
            }

            List<PatientModel> patients = _service.GetAllPatients();

            dvgPatients.Rows.Clear();

            foreach (PatientModel p in patients)
            {
                if (p.GetPatientName().ToLower().Contains(searchName.ToLower()))
                {
                    dvgPatients.Rows.Add(
                        p.GetPatientID(),
                        p.GetPatientName(),
                        p.GetAge(),
                        p.GetGender(),
                        p.GetPhone(),
                        p.GetAddress()
                    );
                }
            }

            if (dvgPatients.Rows.Count > 0)
            {
                MessageBox.Show("Patient Found!");
            }
            else
            {
                MessageBox.Show("Patient Not Found!");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtPatientID.Clear();
            txtPatientName.Clear();
            txtAge.Clear();

            cmbGender.SelectedIndex = -1;

            txtPhone.Clear();
            txtAddress.Clear();

            txtPatientName.Focus();
        }
    }
}
