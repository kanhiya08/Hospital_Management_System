using System;
using System.Collections.Generic;
class Doctor
{
    public string Name { get; set; }
    public int Id { get; set; }
    public string Specialty { get; set; }
public Doctor(string name, int id, string specialty)
    {
        Name = name;
        Id = id;
        Specialty = specialty;
    }
    public void DisplayDoctors()
    {
        Console.WriteLine("Doctor Id:"+ Id);
        Console.WriteLine("Doctor Name:"+ Name);
        Console.WriteLine("Doctor Specialty:"+ Specialty);
        Console.WriteLine("----------------------------");
    }
}
class Patient
{
    public string Name { get; set; }
    public int Id { get; set; }
    public int Age { get; set; }
    public Patient(string name, int id , int age)
    {
        Name = name;
        Id = id;
        Age = age;
    }
    public void DisplayPatient()
    {
        Console.WriteLine("Patient Name:"+ Name);
        Console.WriteLine("Patient Id:"+ Id);
        Console.WriteLine("Patient Age:"+ Age);
        Console.WriteLine("----------------------------");
    }
}
class Appointment
{
    public int Id { get; set; }
    public Doctor Doctor { get; set;}
    public Patient Patient { get; set;}
    public DateTime AppointmentDate { get; set; }

    public Appointment (int id , Doctor doctor, Patient patient, DateTime appointmentDate)
    {
               Id = id;
        Doctor = doctor;
        Patient = patient;
        AppointmentDate = appointmentDate;
    }
    public void DisplayAppointment()
    {
        Console.WriteLine("Appointment Id:"+ Id);
        Console.WriteLine("Doctor Name:"+ Doctor.Name);
        Console.WriteLine("Patient Name:"+ Patient.Name);
        Console.WriteLine("Appointment Date:"+ AppointmentDate);
        Console.WriteLine("----------------------------");
    }
}
class Hospital
{
public List<Doctor> Doctors { get; set; }
public List<Patient> Patients { get; set;}
    public List<Appointment> Appointments { get; set; }

    public Hospital() 
    {
        Doctors = new List<Doctor>();
        Patients = new List<Patient>();
        Appointments = new List<Appointment>();
    }

    public void AddDoctor(Doctor doctor)
    {
        Doctors.Add(doctor);
        Console.WriteLine("Doctor Add Successfully");
    }
    public void AddPatient(Patient patient)
    {
        Patients.Add(patient);
        Console.WriteLine("Patient Add Successfully");
    }
    public void ViewDoctors()
    {
        if (Doctors.Count == 0)
        {
            Console.WriteLine(" No Doctor Found");
            return;
        }
        Console.WriteLine("\n======= Doctors List ======");
        foreach (Doctor doctor in Doctors)
        {
            doctor.DisplayDoctors();
        }
    }
    public void ViewPatients()
    {
        if (Patients.Count == 0)
        {
            Console.WriteLine(" No Patient Found");
            return;
        }
        Console.WriteLine("\n======= Patients List ======");
        foreach (Patient patient in Patients)
        {
            patient.DisplayPatient();
        }
    }
    public void ViewAppointments()
    {
        if (Appointments.Count == 0)
        {
            Console.WriteLine(" No Appointment Found");
            return;
        }
        Console.WriteLine("\n======= Appointments List ======");
        foreach (Appointment appointment in Appointments)
        {
            appointment.DisplayAppointment();
        }
    }
    public Doctor FindDcotorById(int id)
    {
        return Doctors.Find(d=> d.Id == id);
    }
    public Patient FindPatientById(int id)
    {
        return Patients.Find(p => p.Id == id);
    }
    public void BookAppointment(int appointmentId,int doctorId, int patientId, DateTime Date)
    {
        Doctor doctor = FindDcotorById (doctorId);
        Patient patient = FindPatientById(patientId);

        if (doctor == null)
        {
            Console.WriteLine("Doctor Not Found.");
            return;
        }
        if (patient == null )
        {
            Console.WriteLine(" Patient Not Found.");
            return;
        }
        Appointment appointment = new Appointment(appointmentId, doctor, patient, Date);
        Appointments.Add(appointment);
        Console.WriteLine("Appointment Booked Successfully.");
    }
}
class Program
{
    static Hospital hospital = new Hospital();
    static void Main ()
    {
        bool running = true;
        while (running)
        {
            ShowMenu();
            string choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    AddDoctor();
                    break;
                case "2":
                    ViewAllDoctor();
                    break;
                case "3":
                    AddPatient();
                    break;
                case "4":
                    ViewAllPatient();
                    break;
                case "5":
                    BookAppointment();
                    break;
                case "6":
                    ViewAllAppointments();
                    break;
                case "7":
                    running = false;
                    Console.WriteLine("Exiting the program. Goodbye!");
                    break;
                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }
        }
    }
    static void ShowMenu()
    {
        Console.WriteLine("\n===== HOSPITAL MANAGEMENT SYSTEM =====");
        Console.WriteLine("1. Add Doctor");
        Console.WriteLine("2. View All Doctors");
        Console.WriteLine("3. Add Patient");
        Console.WriteLine("4. View All Patients");
        Console.WriteLine("5. Book Appointment");
        Console.WriteLine("6. View All Appointments");
        Console.WriteLine("7. Exit");
        Console.Write("Enter your choice: ");
    }
    static void AddDoctor()
    {
        Console.WriteLine("Enter Doctor ID: ");
        int id =Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Enter Doctor Name: ");
        string name = Console.ReadLine();

        Console.WriteLine("Enter Doctor Specialty: ");
        string specialty = Console.ReadLine();
        Doctor doctor = new Doctor(name, id, specialty);
        hospital.AddDoctor(doctor);
    }
    static void ViewAllDoctor()
    {
        hospital.ViewDoctors();
    }
    static void AddPatient()
    {
        Console.WriteLine("Enter Patient ID:");
        int id = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Enter Patient Name:");
        string name = Console.ReadLine();
        Console.WriteLine("Enter Patient Age:");
        int age = Convert.ToInt32(Console.ReadLine());
        Patient patient = new Patient(name, id, age);
        hospital.AddPatient(patient);
    }
    static void ViewAllPatient()
    {
        hospital.ViewPatients();
    }
    static void BookAppointment()
    {
        Console.WriteLine("Enter Appointment ID:");
        int appointmentId = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Enter Doctor ID:");
        int doctorId = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Enter Patient ID:");
        int patientId = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Enter Appointment Date (yyyy-MM-dd):");
        DateTime date = Convert.ToDateTime(Console.ReadLine());

        hospital.BookAppointment(appointmentId, doctorId, patientId, date);

    }
    static void ViewAllAppointments()
    {
        hospital.ViewAppointments();
    }
}
