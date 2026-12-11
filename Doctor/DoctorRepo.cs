using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesktopAppProject1.Doctor
{
    internal interface DoctorRepo
    {
        void AddDoctor(DoctorModel doctor);
        void UpdateDoctor(DoctorModel doctor);
        void DeleteDoctor(DoctorModel doctor);
        DoctorModel GetDoctorById(int doctorId);
        List<DoctorModel> GetAllDoctors();

    }
}
