using System;
using System.Collections.Generic;
using System.Linq;

namespace PolyclinicLibrary
{
    public class PolyclinicService
    {
        private List<User> users = new List<User>();
        private List<Diagnosis> diagnoses = new List<Diagnosis>();
        private List<DoctorInfo> doctors = new List<DoctorInfo>();
        private List<Prescription> prescriptions = new List<Prescription>();
        private List<Request> requests = new List<Request>();

        private int nextUserId = 1;
        private int nextDiagnosisId = 1;
        private int nextDoctorId = 1;
        private int nextPrescriptionId = 1;
        private int nextRequestId = 1;

        public PolyclinicService()
        {
            users.Add(new User(nextUserId++, "Иванов Иван Иванович", "admin", "admin123", UserRole.Admin, "123-4567"));
            users.Add(new User(nextUserId++, "Петрова Анна Сергеевна", "doctor1", "doc123", UserRole.Doctor, "234-5678"));
            users.Add(new User(nextUserId++, "Сидоров Петр Алексеевич", "patient1", "pat123", UserRole.Patient, "345-6789"));
        }

        public User Authenticate(string login, string password)
        {
            return users.FirstOrDefault(u => u.Login == login && u.PasswordHash == password);
        }

        public void AddDiagnosis(string mkbCode, string name, string description)
        {
            diagnoses.Add(new Diagnosis(nextDiagnosisId++, mkbCode, name, description));
        }

        public List<Diagnosis> GetAllDiagnoses() => diagnoses.ToList();

        public void AddDoctor(string fullName, string specialization, int cabinetNumber)
        {
            doctors.Add(new DoctorInfo(nextDoctorId++, fullName, specialization, cabinetNumber));
        }

        public List<DoctorInfo> GetAllDoctors() => doctors.ToList();

        public Prescription CreatePrescription(int patientId, int doctorId, string medicines, string dosage, int validDays)
        {
            var prescription = new Prescription(
                nextPrescriptionId++,
                patientId,
                doctorId,
                medicines,
                dosage,
                DateTime.Now,
                DateTime.Now.AddDays(validDays)
            );
            prescriptions.Add(prescription);
            return prescription;
        }

        public List<Prescription> GetPrescriptionsByPatient(int patientId)
        {
            return prescriptions.Where(p => p.PatientId == patientId).ToList();
        }

        public Request CreateRequest(int patientId, int desiredDoctorId, DateTime desiredDate)
        {
            var request = new Request(
                nextRequestId++,
                patientId,
                desiredDoctorId,
                desiredDate,
                RequestStatus.Pending,
                DateTime.Now
            );
            requests.Add(request);
            return request;
        }

        public List<Request> GetRequestsByPatient(int patientId)
        {
            return requests.Where(r => r.PatientId == patientId).ToList();
        }

        public void AssignDoctorToPatient(int patientId, int doctorId)
        {
            var patient = users.FirstOrDefault(u => u.Id == patientId && u.Role == UserRole.Patient);
            if (patient != null)
            {
                Console.WriteLine($"[Система] Пациенту {patient.FullName} назначен врач с ID {doctorId}");
            }
        }

        public void ProcessRequest(int requestId, bool approve)
        {
            var request = requests.FirstOrDefault(r => r.Id == requestId);
            if (request != null)
            {
                request.Status = approve ? RequestStatus.Approved : RequestStatus.Rejected;
            }
        }
    }
}