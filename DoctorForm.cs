using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DesktopAppProject1.Doctor;

namespace DesktopApplicationProject_OOP
{
    public partial class DoctorForm : Form
    {
        private DoctorService _service;
        public DoctorForm()
        {
            InitializeComponent();
            _service = new DoctorService();
        }

        private void dvgDoctors_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtDoctorName.Text.Trim() == "")
                {
                    MessageBox.Show("Please enter doctor name.");
                    txtDoctorName.Focus();
                    return;
                }

                decimal fee;

                if (!decimal.TryParse(txtConsultationFee.Text, out fee) || fee < 0)
                {
                    MessageBox.Show("Please enter a valid consultation fee.");
                    txtConsultationFee.Focus();
                    return;
                }

                DoctorModel doctor = new DoctorModel();

                doctor.SetDoctorName(txtDoctorName.Text);
                doctor.SetSpecialization(txtSpecialization.Text);
                doctor.SetPhone(txtPhone.Text);
                doctor.SetGender(cmbGender.Text);
                doctor.SetConsultationFee(fee);

                _service.AddDoctor(doctor);

                MessageBox.Show("Doctor Added Successfully!");

                txtDoctorName.Clear();
                txtSpecialization.Clear();
                txtPhone.Clear();
                cmbGender.SelectedIndex = -1;
                txtConsultationFee.Clear();

                List<DoctorModel> doctors = _service.GetAllDoctors();

                dvgDoctors.Rows.Clear();

                foreach (DoctorModel d in doctors)
                {
                    dvgDoctors.Rows.Add(
                        d.GetDoctorID(),
                        d.GetDoctorName(),
                        d.GetSpecialization(),
                        d.GetPhone(),
                        d.GetGender(),
                        d.GetConsultationFee()
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            try
            {
                List<DoctorModel> doctors = _service.GetAllDoctors();

                dvgDoctors.Rows.Clear();

                foreach (DoctorModel doctor in doctors)
                {
                    dvgDoctors.Rows.Add(
                        doctor.GetDoctorID(),
                        doctor.GetDoctorName(),
                        doctor.GetSpecialization(),
                        doctor.GetPhone(),
                        doctor.GetGender(),
                        doctor.GetConsultationFee()
                    );
                }

                if (doctors.Count > 0)
                {
                    MessageBox.Show("Doctors Loaded Successfully!");
                }
                else
                {
                    MessageBox.Show("No Doctors Found!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void dvgDoctors_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dvgDoctors.Rows[e.RowIndex];

                txtDoctorID.Text = Convert.ToString(row.Cells[0].Value);
                txtDoctorName.Text = Convert.ToString(row.Cells[1].Value);
                txtSpecialization.Text = Convert.ToString(row.Cells[2].Value);
                txtPhone.Text = Convert.ToString(row.Cells[3].Value);
                cmbGender.Text = Convert.ToString(row.Cells[4].Value);
                txtConsultationFee.Text = Convert.ToString(row.Cells[5].Value);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                int doctorID;
                decimal fee;

                if (!int.TryParse(txtDoctorID.Text, out doctorID))
                {
                    MessageBox.Show("Please select a doctor first.");
                    return;
                }

                if (txtDoctorName.Text.Trim() == "")
                {
                    MessageBox.Show("Please enter doctor name.");
                    return;
                }

                if (!decimal.TryParse(txtConsultationFee.Text, out fee) || fee < 0)
                {
                    MessageBox.Show("Please enter a valid consultation fee.");
                    return;
                }

                DoctorModel doctor = new DoctorModel();

                doctor.SetDoctorID(doctorID);
                doctor.SetDoctorName(txtDoctorName.Text);
                doctor.SetSpecialization(txtSpecialization.Text);
                doctor.SetPhone(txtPhone.Text);
                doctor.SetGender(cmbGender.Text);
                doctor.SetConsultationFee(fee);

                _service.UpdateDoctor(doctor);

                MessageBox.Show("Doctor Updated Successfully!");

                List<DoctorModel> doctors = _service.GetAllDoctors();

                dvgDoctors.Rows.Clear();

                foreach (DoctorModel d in doctors)
                {
                    dvgDoctors.Rows.Add(
                        d.GetDoctorID(),
                        d.GetDoctorName(),
                        d.GetSpecialization(),
                        d.GetPhone(),
                        d.GetGender(),
                        d.GetConsultationFee()
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                int doctorID;

                if (!int.TryParse(txtDoctorID.Text, out doctorID))
                {
                    MessageBox.Show("Please select a doctor first.");
                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Are you sure you want to delete this doctor?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    DoctorModel doctor = new DoctorModel();

                    doctor.SetDoctorID(doctorID);

                    _service.DeleteDoctor(doctor);

                    MessageBox.Show("Doctor Deleted Successfully!");

                    List<DoctorModel> doctors = _service.GetAllDoctors();

                    dvgDoctors.Rows.Clear();

                    foreach (DoctorModel d in doctors)
                    {
                        dvgDoctors.Rows.Add(
                            d.GetDoctorID(),
                            d.GetDoctorName(),
                            d.GetSpecialization(),
                            d.GetPhone(),
                            d.GetGender(),
                            d.GetConsultationFee()
                        );
                    }

                    txtDoctorID.Clear();
                    txtDoctorName.Clear();
                    txtSpecialization.Clear();
                    txtPhone.Clear();
                    cmbGender.SelectedIndex = -1;
                    txtConsultationFee.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchName = txtDoctorName.Text.Trim();

            if (searchName == "")
            {
                MessageBox.Show("Please enter doctor name.");
                txtDoctorName.Focus();
                return;
            }

            List<DoctorModel> doctors = _service.GetAllDoctors();

            dvgDoctors.Rows.Clear();

            foreach (DoctorModel d in doctors)
            {
                if (d.GetDoctorName().ToLower().Contains(searchName.ToLower()))
                {
                    dvgDoctors.Rows.Add(
                        d.GetDoctorID(),
                        d.GetDoctorName(),
                        d.GetSpecialization(),
                        d.GetPhone(),
                        d.GetGender(),
                        d.GetConsultationFee()
                    );
                }
            }

            if (dvgDoctors.Rows.Count > 0)
            {
                MessageBox.Show("Doctor Found!");
            }
            else
            {
                MessageBox.Show("Doctor Not Found!");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtDoctorID.Clear();
            txtDoctorName.Clear();
            txtSpecialization.Clear();
            txtPhone.Clear();
            cmbGender.SelectedIndex = -1;
            txtConsultationFee.Clear();

            txtDoctorName.Focus();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
