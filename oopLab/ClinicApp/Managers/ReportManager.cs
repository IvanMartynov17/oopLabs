using ClinicApp.Models;
using ClinicApp.Enums;
using System.Collections.Generic;
using System;
using System.Linq;

namespace ClinicApp.Managers;

public class ReportManager
{
    private readonly AppointmentManager _appointments;
    private readonly DoctorManager _doctors;
    private readonly PatientManager _patients;
    private readonly AnalyticsManager _analytics;

    public ReportManager(AppointmentManager appointments, DoctorManager doctors, PatientManager patients)
    {
        _appointments = appointments ?? throw new ArgumentNullException(nameof(appointments));
        _doctors = doctors ?? throw new ArgumentNullException(nameof(doctors));
        _patients = patients ?? throw new ArgumentNullException(nameof(patients));
        _analytics = new AnalyticsManager(_appointments, _doctors, _patients);
    }

    public IEnumerable<SpecialityReport> GetSpecialityStats()
    {
        var allAppointments = _appointments.GetAll();

        return _doctors.GetAll()
            .GroupBy(d => d.Specialty)
            .Select(group =>
            {
                int[] doctorIds = group.Select(d => d.Id).ToArray();
                var specialityAppointments = allAppointments
                    .Where(a => doctorIds.Contains(a.DoctorId))
                    .ToArray();

                return new SpecialityReport(
                    speciality: group.Key,
                    doctorCount: group.Count(),
                    appointmentCount: specialityAppointments.Length,
                    totalRevenue: specialityAppointments.Sum(a => a.GetCost())
                );
            })
            .OrderByDescending(report => report.TotalRevenue);
    }

    public string? FindBusiestDoctorName()
    {
        return _analytics.ComputeDoctorStats()
            .OrderByDescending(stat => stat.AppointmentCount)
            .FirstOrDefault()?.FullName;
    }

    public IEnumerable<string> GetPatientsWithMultipleVisits(int minVisits)
    {
        return _appointments.GetAll()
            .GroupBy(a => a.PatientId)
            .Where(group => group.Count() >= minVisits)
            .Join(
                _patients.GetAll(),
                group => group.Key,
                patient => patient.Id,
                (group, patient) => patient.FullName
            );
    }

    public IEnumerable<DoctorStats> GetTopEarners(int n)
    {
        return _analytics.ComputeDoctorStats()
            .OrderByDescending(stat => stat.TotalRevenue)
            .Take(n);
    }

    public bool HasAnyUrgentAppointments()
    {
        return _appointments.GetAll()
            .Any(a => a is UrgentAppointment);
    }

    public IEnumerable<Speciality> GetActiveSpecialities()
    {
        return _doctors.GetAll()
            .Select(d => d.Specialty)
            .Distinct()
            .OrderBy(s => s);
    }

    public IEnumerable<(int Year, int Month, decimal Total)> GetMonthlyRevenue()
    {
        return _appointments.GetAll()
            .GroupBy(a => new { a.ScheduledAt.Year, a.ScheduledAt.Month })
            .OrderBy(group => group.Key.Year)
            .ThenBy(group => group.Key.Month)
            .Select(group => (
                Year: group.Key.Year,
                Month: group.Key.Month,
                Total: group.Sum(a => a.GetCost())
            ));
    }
}