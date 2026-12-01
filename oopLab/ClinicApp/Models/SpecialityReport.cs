using ClinicApp.Enums;
using ClinicApp.Utils;

namespace ClinicApp.Models;

public class SpecialityReport
{
    public Speciality Speciality { get; set; }
    public int DoctorCount { get; set; }
    public int AppointmentCount { get; set; }
    public decimal TotalRevenue { get; set; }

    public SpecialityReport(Speciality speciality, int doctorCount, int appointmentCount, decimal totalRevenue)
    {
        Speciality = speciality;
        DoctorCount = doctorCount;
        AppointmentCount = appointmentCount;
        TotalRevenue = totalRevenue;
    }

    public override string ToString()
    {
        string specialityName = ClinicFormatter.FormatSpeciality(Speciality);
        return $"{specialityName} | Лікарів: {DoctorCount} " +
               $"| Прийомів: {AppointmentCount} | Виручка: {TotalRevenue}";
    }
    
}