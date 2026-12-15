namespace clinlic_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Doctor doctor = new Doctor();
            doctor.Age =30;
            doctor.Name = "ali";
            doctor.Address = "damanhour";
            Doctor doctor1 = new Doctor();
            doctor1.Age = 40;
            doctor1.Name = "alilll";
            doctor1 .Address = "damanhour";



            Patient patient = new Patient();
            patient.Name = "mah";
            patient.Age =30;
            patient.Address = "dasad";
            Patient patient1= new Patient();
            patient1.Name = "mkjah";
            patient1.Age = 31;
            patient1.Address = "dasad";



            // List<Person> persons = new List<Person>(); 
            var People= new List<Person>{doctor,patient};
           // persons.Add(patient);
           // persons.Add(doctor);
            foreach (Person person in People) 
            {
                Console.WriteLine( person.Role());
                Console.WriteLine(person.Age);
                Console.WriteLine(person.Name);
                Console.WriteLine(person.Address);
            }
            Appointment app1 = new Appointment(doctor,patient,new DateTime(2026,12,30));
            Appointment app2 = new Appointment(doctor1, patient1, new DateTime(2026, 12, 20));

            var appointments = new List<Appointment> { app1,app2};

            var stored= appointments.OrderBy(a=>a.Date).ToList();


            foreach (Appointment app in stored)
            {
                Console.WriteLine(app.Date);
            }


            Clinic clinic = new Clinic();
            clinic.AddDoctor(doctor);
            clinic.AddDoctor(doctor1);
            clinic.AddPatient(patient);
            clinic.AddPatient(patient1);
            foreach (var person in clinic.GetAll())
            {
                Console.WriteLine($"Role: {person.Role()}, Age: {person.Age}, Name: {person.Name}, Address: {person.Address}");
                
            }

        }
    }
}
