using NUnit.Framework;
using PolyclinicLibrary;  
using System;

namespace PolyclinicLibrary.Tests  
{
    [TestFixture]
    public class ModelsTests
    {
        [Test]
        public void User_Constructor_SetsProperties()
        {
            var user = new User(1, "Тестов Тест", "test", "hash", UserRole.Patient, "123-456");
            
            Assert.AreEqual(1, user.Id);
            Assert.AreEqual("Тестов Тест", user.FullName);
            Assert.AreEqual("test", user.Login);
            Assert.AreEqual("hash", user.PasswordHash);
            Assert.AreEqual(UserRole.Patient, user.Role);
            Assert.AreEqual("123-456", user.Phone);
        }

        [Test]
        public void Diagnosis_Constructor_SetsProperties()
        {
            var diagnosis = new Diagnosis(1, "J45", "Астма", "Аллергическое заболевание");
            
            Assert.That(diagnosis.Id, Is.EqualTo(1));
            Assert.That(diagnosis.MkbCode, Is.EqualTo("J45"));
            Assert.That(diagnosis.Name, Is.EqualTo("Астма"));
            Assert.That(diagnosis.Description, Is.EqualTo("Аллергическое заболевание"));
        }

        [Test]
        public void DoctorInfo_Constructor_SetsProperties()
        {
            var doctor = new DoctorInfo(1, "Смирнова О.В.", "Терапевт", 101);
            
            Assert.That(doctor.Id, Is.EqualTo(1));
            Assert.That(doctor.FullName, Is.EqualTo("Смирнова О.В."));
            Assert.That(doctor.Specialization, Is.EqualTo("Терапевт"));
            Assert.That(doctor.CabinetNumber, Is.EqualTo(101));
        }

        [Test]
        public void Prescription_ValidUntil_CalculatedCorrectly()
        {
            var issueDate = new DateTime(2026, 1, 1);
            var validUntil = issueDate.AddDays(10);
            
            var prescription = new Prescription(1, 3, 2, "Амоксициллин", "500 мг", issueDate, validUntil);
            
            Assert.That(prescription.IssueDate, Is.EqualTo(issueDate));
            Assert.That(prescription.ValidUntil, Is.EqualTo(validUntil));
            Assert.That(prescription.Medicines, Is.EqualTo("Амоксициллин"));
        }

        [Test]
        public void Request_DefaultStatus_Pending()
        {
            var request = new Request(1, 3, 2, DateTime.Today, RequestStatus.Pending, DateTime.Now);
            
            Assert.That(request.Status, Is.EqualTo(RequestStatus.Pending));
            Assert.That(request.PatientId, Is.EqualTo(3));
            Assert.That(request.DesiredDoctorId, Is.EqualTo(2));
        }
    }
}