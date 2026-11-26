using System;
using System.IO;
using System.Text;
using ClinicApp.Events;
using ClinicApp.Models;

namespace ClinicApp.Utils;

public class PatientPassportWriter
{
    private readonly Clinic _clinic;
    private readonly string _directoryPath;

    public PatientPassportWriter(Clinic clinic, string directoryPath = "patients")
    {
        _clinic = clinic ?? throw new ArgumentNullException(nameof(clinic));

        if (string.IsNullOrWhiteSpace(directoryPath))
        {
            throw new ArgumentException("Шлях до теки паспортів не може бути порожнім.", nameof(directoryPath));
        }

        _directoryPath = directoryPath;
        Directory.CreateDirectory(_directoryPath);
    }

    public void OnPatientAdded(object? sender, PatientEventArgs e)
        => WritePassport(e.PatientId);

    public void OnAppointmentCompleted(object? sender, AppointmentEventArgs e)
        => WritePassport(e.PatientId);

    public void OnPlanCompleted(object? sender, TreatmentPlanEventArgs e)
        => WritePassport(e.PatientId);

    private void WritePassport(int patientId)
    {
        Patient? patient = _clinic.Patients.FindById(patientId);
        if (patient == null)
        {
            return;
        }

        Directory.CreateDirectory(_directoryPath);
        string filePath = Path.Combine(_directoryPath, $"passport_{patient.Id}.txt");

        using var writer = new StreamWriter(filePath, append: false, Encoding.UTF8);

        writer.WriteLine($"=== Паспорт пацієнта #{patient.Id} ===");
        writer.WriteLine($"Згенеровано: {DateTime.Now:dd.MM.yyyy HH:mm}");
        writer.WriteLine($"Ім'я: {patient.FullName}");
        writer.WriteLine($"Дата народження: {patient.DateOfBirth:dd.MM.yyyy} ({FormatAge(patient.Age)})");
        writer.WriteLine($"Група крові: {patient.BloodType}   Телефон: {patient.Phone}");

        MedicalRecord[] records = _clinic.MedicalRecords.GetByPatient(patient.Id);

        writer.WriteLine("-- Діагнози --");
        bool hasDiagnoses = false;
        foreach (MedicalRecord record in records)
        {
            if (record is Diagnosis d)
            {
                string chronicTag = d.IsChronic ? " [хронічне]" : "";
                writer.WriteLine($"{d.DiagnosisCode}: {d.Description}{chronicTag}");
                hasDiagnoses = true;
            }
        }
        if (!hasDiagnoses)
        {
            writer.WriteLine("Немає записів.");
        }

        writer.WriteLine("-- Аналізи --");
        bool hasLabs = false;
        foreach (MedicalRecord record in records)
        {
            if (record is LabResult lab)
            {
                string statusWarning = lab.IsNormal ? "" : " ⚠ поза нормою";
                writer.WriteLine($"{lab.TestName}: {lab.Value} {lab.Unit} (норма: {lab.ReferenceRange}){statusWarning}");
                hasLabs = true;
            }
        }
        if (!hasLabs)
        {
            writer.WriteLine("Немає записів.");
        }

        writer.WriteLine("-- Рецепти --");
        bool hasPrescriptions = false;
        foreach (MedicalRecord record in records)
        {
            if (record is Prescription rx)
            {
                string instr = string.IsNullOrWhiteSpace(rx.Instructions) ? "" : $" ({rx.Instructions})";
                writer.WriteLine($"{rx.MedicationName} {rx.Dosage} × {rx.DurationDays} днів{instr}");
                hasPrescriptions = true;
            }
        }
        if (!hasPrescriptions)
        {
            writer.WriteLine("Немає записів.");
        }

        writer.WriteLine("-- Записи --");
        Appointment[] appointments = _clinic.Appointments.GetByPatient(patient.Id);
        if (appointments.Length == 0)
        {
            writer.WriteLine("Немає записів.");
        }
        else
        {
            foreach (Appointment app in appointments)
            {
                writer.WriteLine($"[{app.Id}] {app.GetDescription()} | {app.ScheduledAt:dd.MM.yyyy HH:mm} | {app.Status} | {app.GetCost():F2} грн");
            }
        }

        writer.WriteLine("-- Плани лікування --");
        TreatmentPlan[] plans = _clinic.TreatmentPlans.GetByPatient(patient.Id);
        if (plans.Length == 0)
        {
            writer.WriteLine("Немає планів.");
        }
        else
        {
            foreach (TreatmentPlan plan in plans)
            {
                writer.WriteLine($"[{plan.Id}] {plan.Diagnosis} | {plan.DurationDays} днів | {plan.Status}");
            }
        }

        decimal debt = _clinic.Billing.GetPatientDebt(patient.Id);
        writer.WriteLine($"Заборгованість: {debt:F2} грн");
    }

    private static string FormatAge(int age)
    {
        int mod100 = age % 100;
        int mod10 = age % 10;

        if (mod100 is >= 11 and <= 14)
            return $"{age} років";

        return mod10 switch
        {
            1 => $"{age} рік",
            2 or 3 or 4 => $"{age} роки",
            _ => $"{age} років"
        };
    }
}