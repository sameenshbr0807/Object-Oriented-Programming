using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesktopAppProject1.Doctor
{
    internal class DoctorModel
    {
            private int doctorID;
            private string doctorName;
            private string specialization;
            private string phone;
            private string gender;
            private decimal consultationFee;
            public DoctorModel()
            {
            }
            public DoctorModel(int doctorID, string doctorName,
                string specialization, string phone,
                string gender, decimal consultationFee)
            {
                this.doctorID = doctorID;
                this.doctorName = doctorName;
                this.specialization = specialization;
                this.phone = phone;
                this.gender = gender;
                this.consultationFee = consultationFee;
            }
            public void SetDoctorID(int doctorID)
            {
                this.doctorID = doctorID;
            }

            public int GetDoctorID()
            {
                return doctorID;
            }
            public void SetDoctorName(string doctorName)
            {
                this.doctorName = doctorName;
            }

            public string GetDoctorName()
            {
                return doctorName;
            }
            public void SetSpecialization(string specialization)
            {
                this.specialization = specialization;
            }

        public string GetSpecialization()
        {
            return specialization;
        }
            public void SetPhone(string phone)
            {
                this.phone = phone;
            }

            public string GetPhone()
            {
                return phone;
            }
            public void SetGender(string gender)
            {
                this.gender = gender;
            }

            public string GetGender()
            {
                return gender;
            }
            public void SetConsultationFee(decimal consultationFee)
            {
                this.consultationFee = consultationFee;
            }

            public decimal GetConsultationFee()
            {
                return consultationFee;
            }
            public override string ToString()
            {
                return "Doctor ID: " + doctorID +
                       "\nDoctor Name: " + doctorName +
                       "\nSpecialization: " + specialization +
                       "\nPhone: " + phone +
                       "\nGender: " + gender +
                       "\nConsultation Fee: " + consultationFee;
            }
        }
    }
