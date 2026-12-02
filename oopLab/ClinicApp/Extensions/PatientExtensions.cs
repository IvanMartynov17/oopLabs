using System;
using System.Collections.Generic;
using System.Linq;
using ClinicApp.Enums;
using ClinicApp.Models;

namespace ClinicApp.Extensions;

public static class PatientExtensions
{
    public static IEnumerable<Patient> Adults(this IEnumerable<Patient> source)
    {
        ArgumentNullException.ThrowIfNull(source);
        return source.Where(p => p.Age >= 18);
    }

    public static IEnumerable<Patient> ByBloodType(this IEnumerable<Patient> source, BloodType bloodType)
    {
        ArgumentNullException.ThrowIfNull(source);
        return source.Where(p => p.BloodType == bloodType);
    }

    public static IEnumerable<Patient> WithAppointments(this IEnumerable<Patient> source, IEnumerable<Appointment> appointments)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(appointments);

        var appointmentList = appointments as ICollection<Appointment> ?? appointments.ToList();
        return source.Where(p => appointmentList.Any(a => a.PatientId == p.Id));
    }
}