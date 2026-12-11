using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesktopAppProject1.Patient
{
    internal class PatientService
    {
   
            private PatientRepo _repo;

            public PatientService()
            {
                _repo = new PatientRepoDB();
            }
            public void AddPatient(PatientModel patient)
            {
                if (patient != null)
                {
                    if (patient.GetPatientName() != "" &&
                        patient.GetAge() > 0)
                    {
                        _repo.AddPatient(patient);
                        Console.WriteLine("Patient Added Successfully!");
                    }
                    else
                    {
                        Console.WriteLine("Invalid Patient Information!");
                    }
                }
                else
                {
                    Console.WriteLine("Patient cannot be empty!");
                }
            }
        public void UpdatePatient(PatientModel patient)
        {
            if (patient != null)
            {
                _repo.UpdatePatient(patient);
                Console.WriteLine("Patient Updated Successfully!");
            }
            else
            {
                Console.WriteLine("Patient not found!");
            }
        }
            public void DeletePatient(PatientModel patient)
            {
                if (patient != null)
                {
                    _repo.DeletePatient(patient);
                    Console.WriteLine("Patient Deleted Successfully!");
                }
                else
                {
                    Console.WriteLine("Patient not found!");
                }
            }
            public PatientModel GetPatientById(int patientID)
            {
                if (patientID > 0)
                {
                    PatientModel patient = _repo.GetPatientById(patientID);

                    if (patient != null)
                    {
                        return patient;
                    }
                    else
                    {
                        Console.WriteLine("Patient not found!");
                        return null;
                    }
                }
                else
                {
                    Console.WriteLine("Invalid Patient ID!");
                    return null;
                }
            }
            public List<PatientModel> GetAllPatients()
            {
                List<PatientModel> patients = _repo.GetAllPatients();

                if (patients != null)
                {
                    return patients;
                }
                else
                {
                    Console.WriteLine("No patients found!");
                    return new List<PatientModel>();
                }
            }
        }
    }
