using DesktopAppProject1.Appointment;
using DesktopAppProject1.Appointment;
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
using DesktopAppProject1.Patient;
using DesktopAppProject1.Doctor;

namespace DesktopApplicationProject_OOP
{
    public partial class AppointmentForm : Form
    {
        private AppointmentService _service;
        private PatientService _patientService;
        private DoctorService _doctorService;
        private List<PatientModel> patientsList;
        private List<DoctorModel> doctorsList;
        public AppointmentForm()
        {
            InitializeComponent();
            _service = new AppointmentService();
            _patientService = new PatientService();
            _doctorService = new DoctorService();
            LoadPatients();
            LoadDoctors();
            LoadStatus();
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
        private void LoadDoctors()
        {
            cmbDoctor.Items.Clear();

            doctorsList = _doctorService.GetAllDoctors();

            foreach (DoctorModel doctor in doctorsList)
            {
                cmbDoctor.Items.Add(doctor.GetDoctorName());
            }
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
        private int GetSelectedDoctorID()
        {
            int index = cmbDoctor.SelectedIndex;

            if (index >= 0)
            {
                return doctorsList[index].GetDoctorID();
            }

            return -1;
        }
        private void LoadStatus()
        {
            cmbStatus.Items.Clear();

            cmbStatus.Items.Add("Scheduled");
            cmbStatus.Items.Add("Completed");
            cmbStatus.Items.Add("Cancelled");

            cmbStatus.SelectedIndex = 0;
        }
        private void LoadAppointments()
        {
            dvgAppointment.Rows.Clear();

            List<AppointmentModel> appointments = _service.GetAllAppointments();

            foreach (AppointmentModel appointment in appointments)
            {
                dvgAppointment.Rows.Add(
                    appointment.GetAppointmentID(),
                    appointment.GetPatientID(),
                    appointment.GetDoctorID(),
                    appointment.GetAppointmentDate().ToShortDateString(),
                    appointment.GetAppointmentTime().ToString(),
                    appointment.GetStatus(),
                    appointment.GetReason()
                );
            }
        }

        private void lblDoctor_Click(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            int patientID = GetSelectedPatientID();
            int doctorID = GetSelectedDoctorID();

            if (patientID == -1 || doctorID == -1)
            {
                MessageBox.Show("Please select Patient and Doctor.");
                return;
            }

            AppointmentModel appointment = new AppointmentModel(
                0,
                patientID,
                doctorID,
                dtpAppointmentDate.Value.Date,
                dtpAppointmentTime.Value.TimeOfDay,
                cmbStatus.Text,
                txtReason.Text
            );

            try
            {
                _service.AddAppointment(appointment);
                LoadAppointments();

                MessageBox.Show("Appointment added successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            LoadAppointments();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtAppointmentID.Text == "")
            {
                MessageBox.Show("Please select an appointment first.");
                return;
            }

            int patientID = GetSelectedPatientID();
            int doctorID = GetSelectedDoctorID();

            if (patientID == -1 || doctorID == -1)
            {
                MessageBox.Show("Please select Patient and Doctor.");
                return;
            }

            AppointmentModel appointment = new AppointmentModel(
                Convert.ToInt32(txtAppointmentID.Text),
                patientID,
                doctorID,
                dtpAppointmentDate.Value.Date,
                dtpAppointmentTime.Value.TimeOfDay,
                cmbStatus.Text,
                txtReason.Text
            );

            try
            {
                _service.UpdateAppointment(appointment);

                LoadAppointments();

                MessageBox.Show("Appointment updated successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void dvgAppointment_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dvgAppointment.Rows[e.RowIndex];

            txtAppointmentID.Text = row.Cells[0].Value.ToString();

            int patientID = Convert.ToInt32(row.Cells[1].Value);
            int doctorID = Convert.ToInt32(row.Cells[2].Value);

            for (int i = 0; i < patientsList.Count; i++)
            {
                if (patientsList[i].GetPatientID() == patientID)
                {
                    cmbPatient.SelectedIndex = i;
                    break;
                }
            }

            for (int i = 0; i < doctorsList.Count; i++)
            {
                if (doctorsList[i].GetDoctorID() == doctorID)
                {
                    cmbDoctor.SelectedIndex = i;
                    break;
                }
            }

            dtpAppointmentDate.Value = Convert.ToDateTime(row.Cells[3].Value);

            dtpAppointmentTime.Value = DateTime.Today.Add(
                TimeSpan.Parse(row.Cells[4].Value.ToString())
            );

            cmbStatus.Text = row.Cells[5].Value.ToString();

            txtReason.Text = row.Cells[6].Value.ToString();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtAppointmentID.Text == "")
            {
                MessageBox.Show("Please select an appointment first.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this appointment?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                try
                {
                    AppointmentModel appointment = new AppointmentModel();

                    appointment.SetAppointmentID(
                        Convert.ToInt32(txtAppointmentID.Text)
                    );

                    _service.DeleteAppointment(appointment);

                    LoadAppointments();

                    MessageBox.Show("Appointment deleted successfully!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        { 
            if (txtSearchAppointmentID.Text == "")
            {
                MessageBox.Show("Please enter Appointment ID.");
                return;
            }

            try
            {
                int appointmentID = Convert.ToInt32(txtSearchAppointmentID.Text);

                AppointmentModel appointment = _service.GetAppointmentById(appointmentID);

                if (appointment != null)
                {
                    dvgAppointment.Rows.Clear();

                    dvgAppointment.Rows.Add(
                        appointment.GetAppointmentID(),
                        appointment.GetPatientID(),
                        appointment.GetDoctorID(),
                        appointment.GetAppointmentDate().ToShortDateString(),
                        appointment.GetAppointmentTime().ToString(),
                        appointment.GetStatus(),
                        appointment.GetReason()
                    );

                    MessageBox.Show("Appointment found!");
                }
                else
                {
                    dvgAppointment.Rows.Clear();
                    MessageBox.Show("Appointment not found.");
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter a valid numeric Appointment ID.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtAppointmentID.Clear();
            txtSearchAppointmentID.Clear();
            cmbPatient.SelectedIndex = -1;
            cmbDoctor.SelectedIndex = -1;
            cmbStatus.SelectedIndex = -1;
            dtpAppointmentDate.Value = DateTime.Today;
            dtpAppointmentTime.Value = DateTime.Now;
            txtReason.Clear();
            dvgAppointment.ClearSelection();
        }
        private void cmbPatient_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}

