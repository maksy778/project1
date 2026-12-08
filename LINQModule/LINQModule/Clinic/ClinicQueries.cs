using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace LINQModule.Clinic
{
    public class ClinicQueries
    {
        // 1. Знайти всіх лікарів певної спеціальності
        public static List<Doctor> GetDoctorsBySpecialty(
            List<Doctor> doctors, string specialty)
        {
            return doctors
                .Where(d => d.Specialty == specialty)
                .ToList();
        }

        // 2. Знайти пацієнтів, народжених після певного року
        public static List<Patient> GetPatientsAfterYear(
            List<Patient> patients, int year)
        {
            return patients
                .Where(p => p.BirthYear > year)
                .ToList();
        }

        // 3. Знайти прийоми конкретного лікаря
        public static List<Appointment> GetDoctorAppointments(
            List<Appointment> appointments, int doctorId)
        {
            return appointments
                .Where(a => a.DoctorId == doctorId)
                .ToList();
        }

        // 4. Знайти прийоми конкретного пацієнта
        public static List<Appointment> GetPatientAppointments(
            List<Appointment> appointments, int patientId)
        {
            return appointments
                .Where(a => a.PatientId == patientId)
                .ToList();
        }

        // 5. Знайти прийоми дорожчі за вказану суму
        public static List<Appointment> GetExpensiveAppointments(
            List<Appointment> appointments, decimal price)
        {
            return appointments
                .Where(a => a.Cost.HasValue && a.Cost.Value > price)
                .ToList();
        }

        // 6. Відсортувати лікарів за іменем
        public static List<Doctor> SortDoctorsByName(
            List<Doctor> doctors)
        {
            return doctors
                .OrderBy(d => d.Name)
                .ToList();
        }

        // 7. Порахувати кількість прийомів
        public static int CountAppointments(
            List<Appointment> appointments)
        {
            return appointments.Count();
        }

        // 8. Знайти найдорожчий прийом
        public static Appointment GetMostExpensiveAppointment(
            List<Appointment> appointments)
        {
            return appointments
                .Where(a => a.Cost.HasValue)
                .OrderByDescending(a => a.Cost.Value)
                .FirstOrDefault();
        }
    }
}
