using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clinlic_System
{
    internal class Appointment
    {
        Doctor doctor;
        Patient patient;
        DateTime date;
        public DateTime Date {  get { return date; } set { date = value; } }


        public Appointment()
        {
            
        }
        public Appointment(Doctor _doctor,Patient _patient,DateTime _date)
        {
            if (_date < DateTime.Now)
            {
                throw new ArgumentException("date is passed");
            }
            doctor= _doctor;
            patient= _patient;
            date= _date;
        }
    }
}
