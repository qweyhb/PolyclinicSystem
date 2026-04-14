using System;
using System.Collections.Generic;

namespace PolyclinicLibrary
{
    public enum UserRole
    {
        Admin,
        Doctor,
        Patient
    }

    public enum RequestStatus
    {
        Pending,
        Approved,
        Rejected
    }

    public class User
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Login { get; set; }
        public string PasswordHash { get; set; }
        public UserRole Role { get; set; }
        public string Phone { get; set; }

        public User(int id, string fullName, string login, string password, UserRole role, string phone)
        {
            Id = id;
            FullName = fullName;
            Login = login;
            PasswordHash = password; 
            Role = role;
            Phone = phone;
        }
    }

    public class Diagnosis
    {
        public int Id { get; set; }
        public string MkbCode { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        public Diagnosis(int id, string mkbCode, string name, string description)
        {
            Id = id;
            MkbCode = mkbCode;
            Name = name;
            Description = description;
        }
    }

    public class DoctorInfo
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Specialization { get; set; }
        public int CabinetNumber { get; set; }

        public DoctorInfo(int id, string fullName, string specialization, int cabinetNumber)
        {
            Id = id;
            FullName = fullName;
            Specialization = specialization;
            CabinetNumber = cabinetNumber;
        }
    }

    public class Prescription
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public int DoctorId { get; set; }
        public string Medicines { get; set; }
        public string Dosage { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime ValidUntil { get; set; }

        public Prescription(int id, int patientId, int doctorId, string medicines, string dosage, DateTime issueDate, DateTime validUntil)
        {
            Id = id;
            PatientId = patientId;
            DoctorId = doctorId;
            Medicines = medicines;
            Dosage = dosage;
            IssueDate = issueDate;
            ValidUntil = validUntil;
        }
    }

    public class Request
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public int DesiredDoctorId { get; set; }
        public DateTime DesiredDate { get; set; }
        public RequestStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }

        public Request(int id, int patientId, int desiredDoctorId, DateTime desiredDate, RequestStatus status, DateTime createdAt)
        {
            Id = id;
            PatientId = patientId;
            DesiredDoctorId = desiredDoctorId;
            DesiredDate = desiredDate;
            Status = status;
            CreatedAt = createdAt;
        }
    }
}