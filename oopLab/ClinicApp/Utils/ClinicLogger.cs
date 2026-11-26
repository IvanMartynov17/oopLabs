using System;
using System.IO;
using ClinicApp.Events;
using System.Text;

namespace ClinicApp.Utils;

public class ClinicLogger
{
    private readonly string _logPath;

    public ClinicLogger(string logPath = "ClinicApp/clinic.log")
    {
        if (string.IsNullOrWhiteSpace(logPath))
        {
            throw new ArgumentException("Шлях до файлу лога не може бути порожнім.", nameof(logPath));
        }

        _logPath = logPath;
    }
    
    public void LogInfo(string message) => WriteEntry("INFO ", message);
    public void LogWarning(string message) => WriteEntry("WARN ", message);
    public void LogError(string message) => WriteEntry("ERROR", message);

    public void OnPatientAdded(object? sender, PatientEventArgs e)
        => LogInfo($"Новий пацієнт #{e.PatientId}: {e.FullName}");

    public void OnAppointmentBooked(object? sender, AppointmentEventArgs e)
        => LogInfo($"Запис #{e.AppointmentId} створено: пацієнт #{e.PatientId} → лікар #{e.DoctorId}");

    public void OnUrgentAppointmentBooked(object? sender, AppointmentEventArgs e)
    {
        string note = string.IsNullOrWhiteSpace(e.Notes) ? "без уточнення" : e.Notes;
        LogWarning($"ТЕРМІНОВИЙ запис #{e.AppointmentId}: {note}");

        Directory.CreateDirectory("alerts");
        string alertFile = Path.Combine("alerts", $"urgent_{DateTime.Now:yyyy-MM-dd}.txt");
        string alertLine = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] ТЕРМІНОВИЙ запис #{e.AppointmentId} (пацієнт #{e.PatientId} → лікар #{e.DoctorId}): {note}";
        File.AppendAllText(alertFile, alertLine + Environment.NewLine, Encoding.UTF8);
    }

    public void OnAppointmentCancelled(object? sender, AppointmentEventArgs e)
    {
        string reasonSuffix = string.IsNullOrWhiteSpace(e.Notes) ? "" : $" (причина: {e.Notes})";
        LogInfo($"Запис #{e.AppointmentId} скасовано{reasonSuffix}");
    }

    public void OnAppointmentCompleted(object? sender, AppointmentEventArgs e)
        => LogInfo($"Запис #{e.AppointmentId} завершено");

    public void OnPaymentReceived(object? sender, PaymentEventArgs e)
        => LogInfo($"Оплата запису #{e.AppointmentId}: {e.Amount:F2} грн");

    public void OnPlanCompleted(object? sender, TreatmentPlanEventArgs e)
        => LogInfo($"План лікування #{e.PlanId} завершено (пацієнт #{e.PatientId}, {e.Diagnosis})");

    public string[] GetLastLines(int count)
    {
        if (count <= 0 || !Exists())
        {
            return Array.Empty<string>();
        }
        string[] allLines = File.ReadAllLines(_logPath, Encoding.UTF8);
        int skipCount = Math.Max(0, allLines.Length - count);
        int resultLength = Math.Min(allLines.Length, count);
        
        string[] result = new string[resultLength];
        for (int i = 0; i < resultLength; i++)
        {
            result[i] = allLines[skipCount + i];
        }
        
        return result;
    }

    public void Clear()
    {
        File.WriteAllText(_logPath, string.Empty, Encoding.UTF8);
    }

    public bool Exists()
    {
        return File.Exists(_logPath);
    }

    private void WriteEntry(string level, string message)
    {
        string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        string line = $"[{timestamp}] [{level}] {message}{Environment.NewLine}";
        File.AppendAllText(_logPath, line, Encoding.UTF8);
    }
}