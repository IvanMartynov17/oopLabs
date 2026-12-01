using ClinicApp.Models;
using System;
using System.Collections.Generic;

namespace ClinicApp.Managers;

public class AnalyticsManager
{
    private readonly AppointmentManager _appointments;
    private readonly DoctorManager _doctors;
    private readonly PatientManager _patients;

    public AnalyticsManager(AppointmentManager appointments, DoctorManager doctors, PatientManager patients)
    {
        _appointments = appointments ?? throw new ArgumentNullException(nameof(appointments));
        _doctors = doctors ?? throw new ArgumentNullException(nameof(doctors));
        _patients = patients ?? throw new ArgumentNullException(nameof(patients));
    }

    public IEnumerable<DoctorStats> ComputeDoctorStats()
    {
        var allAppointments = _appointments.GetAll();

        return _doctors.GetAll().Select(doctor =>
        {
            var doctorAppointments = allAppointments
                .Where(a => a.DoctorId == doctor.Id)
                .ToArray();

            int count = doctorAppointments.Count();
            decimal revenue = doctorAppointments.Sum(a => a.GetCost());
            DateTime lastDate = doctorAppointments.Any()
                ? doctorAppointments.Max(a => a.ScheduledAt)
                : DateTime.MinValue;

            return new DoctorStats(doctor.Id, doctor.FullName, count, revenue, lastDate);
        });
    }

    public IEnumerable<PatientStats> ComputePatientStats()
    {
        var allAppointments = _appointments.GetAll();

        return _patients.GetAll().Select(patient =>
        {
            var patientAppointments = allAppointments
                .Where(a => a.PatientId == patient.Id)
                .ToArray();

            int count = patientAppointments.Count();
            decimal spent = patientAppointments.Sum(a => a.GetCost());
            DateTime lastDate = patientAppointments.Any()
                ? patientAppointments.Max(a => a.ScheduledAt)
                : DateTime.MinValue;

            return new PatientStats(patient.Id, patient.FullName, count, spent, lastDate);
        });
    }
}