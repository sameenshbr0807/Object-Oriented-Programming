using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesktopAppProject1.Doctor
{
    internal class DoctorService
    {
            private DoctorRepo _repo;

            public DoctorService()
            {
                _repo = new DoctorRepoDB();
            }
            public void AddDoctor(DoctorModel doctor)
            {
                if (doctor != null)
                {
                    if (doctor.GetDoctorName() != "")
                    {
                        _repo.AddDoctor(doctor);
                        Console.WriteLine("Doctor Added Successfully!");
                    }
                    else
                    {
                        Console.WriteLine("Doctor Name is Required!");
                    }
                }
                else
                {
                    Console.WriteLine("Doctor cannot be empty!");
                }
            }
            public void UpdateDoctor(DoctorModel doctor)
            {
                if (doctor != null)
                {
                    _repo.UpdateDoctor(doctor);
                    Console.WriteLine("Doctor Updated Successfully!");
                }
                else
                {
                    Console.WriteLine("Doctor not found!");
                }
            }
            public void DeleteDoctor(DoctorModel doctor)
            {
                if (doctor != null)
                {
                    _repo.DeleteDoctor(doctor);
                    Console.WriteLine("Doctor Deleted Successfully!");
                }
                else
                {
                    Console.WriteLine("Doctor not found!");
                }
            }
            public DoctorModel GetDoctorById(int doctorID)
            {
                if (doctorID > 0)
                {
                    DoctorModel doctor = _repo.GetDoctorById(doctorID);

                    if (doctor != null)
                    {
                        return doctor;
                    }
                    else
                    {
                        Console.WriteLine("Doctor not found!");
                        return null;
                    }
                }
                else
                {
                    Console.WriteLine("Invalid Doctor ID!");
                    return null;
                }
            }
            public List<DoctorModel> GetAllDoctors()
            {
                List<DoctorModel> doctors = _repo.GetAllDoctors();

                if (doctors != null)
                {
                    return doctors;
                }
                else
                {
                    Console.WriteLine("No Doctors Found!");
                    return new List<DoctorModel>();
                }
            }
        }
    }
