using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clinlic_System
{
    internal class Clinic
    {
        List<Doctor> doctors;
        List<Patient> patients;
        //List<Appointment> appointments;
        public Clinic()
        {
            doctors = new List<Doctor>();
            patients = new List<Patient>();
        }

        public void AddDoctor(Doctor doctor)
        {
            doctors.Add(doctor);
        }

        public void AddPatient(Patient patient)
        {
            patients.Add(patient);

        }
        //public List<Doctor> GetDoctors()
        //{
        //    return doctors;
        //}
        //public List<Patient> GetPatients()
        //{
        //    return patients;
        //}
        public List<Person> GetAll()
        {
            var people=new List<Person>();
            people.AddRange(doctors);
            people.AddRange(patients);
            return people;

        }
    }
}
