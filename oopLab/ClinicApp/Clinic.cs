using ClinicApp.Models;
using ClinicApp.Enums;
using ClinicApp.Managers;
using ClinicApp.Utils;
using ClinicApp.Events;

namespace ClinicApp;
public class Clinic
{
    public string Name { get; }
    public PatientManager Patients { get; }
    public DoctorManager Doctors { get; }
    public AppointmentManager Appointments { get; }
    public WaitingQueue<Patient> WaitingRoom { get; }
    public BillingManager Billing { get; }
    public MedicalRecordManager MedicalRecords { get; }
    public AnalyticsManager Analytics { get; }
    
    public TreatmentPlanManager TreatmentPlans { get; }
    public ClinicLogger Logger { get; }
    public ClinicExporter Exporter { get; }
    public SessionManager Session { get; }
    public PatientPassportWriter Passport { get; }
    public SessionEventTracker Tracker { get; }
    public ReportManager Reports { get; }
    public AppointmentPipeline Pipeline { get; }
    
    public Clinic(string name)
    {
        Name = name;
        Patients = new PatientManager();
        Doctors = new DoctorManager();
        Appointments = new AppointmentManager(Patients, Doctors);
        Analytics = new AnalyticsManager(Appointments, Doctors, Patients);
        MedicalRecords = new MedicalRecordManager();
        
        Billing = new BillingManager(Appointments);
        WaitingRoom = new WaitingQueue<Patient>();
        TreatmentPlans = new TreatmentPlanManager();
        Logger = new ClinicLogger();
        Exporter = new ClinicExporter(this);
        Session = new SessionManager();
        Passport = new PatientPassportWriter(this);
        Tracker = new SessionEventTracker(this);
        Reports = new ReportManager(Appointments, Doctors, Patients);
        Pipeline = new AppointmentPipeline();
        
        SubscribeEvents();
    }
    
    private void SubscribeEvents()
    {
        Patients.PatientAdded += Logger.OnPatientAdded;
        Appointments.AppointmentBooked += Logger.OnAppointmentBooked;
        Appointments.UrgentAppointmentBooked += Logger.OnUrgentAppointmentBooked;
        Appointments.AppointmentCancelled += Logger.OnAppointmentCancelled;
        Appointments.AppointmentCompleted += Logger.OnAppointmentCompleted;
        Billing.PaymentReceived += Logger.OnPaymentReceived;
        TreatmentPlans.PlanCompleted += Logger.OnPlanCompleted;

        Patients.PatientAdded += Passport.OnPatientAdded;
        Appointments.AppointmentCompleted += Passport.OnAppointmentCompleted;
        TreatmentPlans.PlanCompleted += Passport.OnPlanCompleted;

        Patients.PatientAdded += Tracker.OnPatientAdded;
        Appointments.AppointmentBooked += Tracker.OnAppointmentBooked;
        Appointments.UrgentAppointmentBooked += Tracker.OnUrgentAppointmentBooked;
        Appointments.AppointmentCancelled += Tracker.OnAppointmentCancelled;
        Appointments.AppointmentCompleted += Tracker.OnAppointmentCompleted;
        Billing.PaymentReceived += Tracker.OnPaymentReceived;
        TreatmentPlans.PlanCompleted += Tracker.OnPlanCompleted;
    }
    public void DisplaySchedule(DateTime date)
    {
        Console.WriteLine($"\tРозклад на {date:dd.MM.yyyy}");
        Appointment[] onDate = Appointments.GetByDate(date);
        Appointments.DisplayList(onDate);
    }

    public void GenerateReport()
    {
        Appointment[] upcoming = Appointments.GetUpcoming();
        Doctor[] allDoctors = Doctors.GetAll();
        Console.WriteLine($"\t Звіт — {Name}");

        Console.WriteLine($"Пацієнтів:          {Patients.Count}");
        Console.WriteLine($"Лікарів:            {Doctors.Count}");
        Console.WriteLine($"Майбутніх записів:  {upcoming.Length}");
        Console.WriteLine("Навантаження лікарів (майбутні записи):");

        for (int i = 0; i < allDoctors.Length; i++)
        {
            int count = 0;
            for (int j = 0; j < upcoming.Length; j++)
            {
                if (upcoming[j].DoctorId == allDoctors[i].Id)
                {
                    count++;
                }
            }

            Console.WriteLine($"  {allDoctors[i].FullName} ({allDoctors[i].Specialty}): {count} записів");
        }
        
    }
    
}