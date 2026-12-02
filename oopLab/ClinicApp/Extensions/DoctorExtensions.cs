using ClinicApp.Models;
using ClinicApp.Enums;
using System.Linq;
using System;
using System.Collections.Generic;

namespace ClinicApp.Extensions;

public static class DoctorExtensions
{
    public static IEnumerable<Doctor> BySpeciality(this IEnumerable<Doctor> source, Speciality speciality)
    {
        ArgumentNullException.ThrowIfNull(source);
        return source.Where(d => d.Specialty == speciality);
    }

    public static IEnumerable<Doctor> Available(this IEnumerable<Doctor> source)
    {
        ArgumentNullException.ThrowIfNull(source);
        return source.Where(d => d.IsAvailableNow);
    }

    public static IEnumerable<Doctor> WithAppointments(this IEnumerable<Doctor> source,
        IEnumerable<Appointment> appointments)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(appointments);

        var appointmentList = appointments as ICollection<Appointment> ?? appointments.ToList();
        return source.Where(d => appointmentList.Any(a => a.DoctorId == d.Id));
    }
}