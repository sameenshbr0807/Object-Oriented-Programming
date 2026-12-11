using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace DesktopAppProject1.Patient
{
    internal class PatientModel
    {
           
            private int patientID;
            private string patientName;
            private int age;
            private string gender;
            private string phone;
            private string address;

            public PatientModel()
            {
            }

            public PatientModel(int patientID, string patientName,
                int age, string gender, string phone, string address)
            {
                this.patientID = patientID;
                this.patientName = patientName;
                this.age = age;
                this.gender = gender;
                this.phone = phone;
                this.address = address;
            }
            public void SetPatientID(int patientID)
            {
                this.patientID = patientID;
            }

            public int GetPatientID()
            {
                return patientID;
            }

            public void SetPatientName(string patientName)
            {
                this.patientName = patientName;
            }

            public string GetPatientName()
            {
                return patientName;
            }

            public void SetAge(int age)
            {
                this.age = age;
            }

            public int GetAge()
            {
                return age;
            }

            public void SetGender(string gender)
            {
                this.gender = gender;
            }

            public string GetGender()
            {
                return gender;
            }

            public void SetPhone(string phone)
            {
                this.phone = phone;
            }

            public string GetPhone()
            {
                return phone;
            }

            public void SetAddress(string address)
            {
                this.address = address;
            }

            public string GetAddress()
            {
                return address;
            }
            public override string ToString()
            {
                return "PatientID: " + patientID +
                       "\nPatientName: " + patientName +
                       "\nAge: " + age +
                       "\nGender: " + gender +
                       "\nPhone: " + phone +
                       "\nAddress: " + address;
        }
    }
}
