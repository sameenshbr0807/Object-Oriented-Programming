using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesktopAppProject1.Patient
{
    internal interface PatientRepo
    {
        void AddPatient(PatientModel patient);
        void UpdatePatient(PatientModel patient);
        void DeletePatient(PatientModel patient);
        PatientModel GetPatientById(int patientID);
        List<PatientModel> GetAllPatients();
    }
}
