using System;
using System.Collections.Generic;
using System.Linq;
using ClinicApp.Models;

namespace ClinicApp.Managers;

public class AppointmentFilter
{
    private Func<Appointment, bool>? _predicate;

    public AppointmentFilter Add(Func<Appointment, bool> predicate)
    {
        ArgumentNullException.ThrowIfNull(predicate);

        if (_predicate is null)
        {
            _predicate = predicate;
        }
        else
        {
            var previous = _predicate;
            _predicate = a => previous(a) && predicate(a);
        }

        return this;
    }

    public AppointmentFilter And(Func<Appointment, bool> predicate)
        => Add(predicate);

    public AppointmentFilter Or(Func<Appointment, bool> predicate)
    {
        ArgumentNullException.ThrowIfNull(predicate);

        if (_predicate is null)
        {
            _predicate = predicate;
        }
        else
        {
            var previous = _predicate;
            _predicate = a => previous(a) || predicate(a);
        }

        return this;
    }

    public AppointmentFilter Negate()
    {
        if (_predicate is not null)
        {
            var previous = _predicate;
            _predicate = a => !previous(a);
        }

        return this;
    }

    public IEnumerable<Appointment> Apply(IEnumerable<Appointment> source)
    {
        ArgumentNullException.ThrowIfNull(source);
        return _predicate is null ? source : source.Where(_predicate);
    }

    public void Reset()
        => _predicate = null;
}