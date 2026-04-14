using NUnit.Framework;
using PolyclinicLibrary;  
using System;
using System.Linq;

namespace PolyclinicLibrary.Tests  
{
    [TestFixture]
    public class PolyclinicServiceTests
    {
        private PolyclinicService service;

        [SetUp]
        public void Setup()
        {
            service = new PolyclinicService();
        }

        [Test]
        public void Authenticate_ValidAdmin_ReturnsUser()
        {
            var user = service.Authenticate("admin", "admin123");
            
            Assert.That(user, Is.Not.Null);
            Assert.That(user.Role, Is.EqualTo(UserRole.Admin));
            Assert.That(user.FullName, Is.EqualTo("Иванов Иван Иванович"));
        }

        [Test]
        public void Authenticate_InvalidLogin_ReturnsNull()
        {
            var user = service.Authenticate("wrong", "pass");
            Assert.That(user, Is.Null);
        }

        [Test]
        public void Authenticate_WrongPassword_ReturnsNull()
        {
            var user = service.Authenticate("admin", "wrong");
            Assert.That(user, Is.Null);
        }

        [Test]
        public void AddDiagnosis_Valid_AddsDiagnosis()
        {
            service.AddDiagnosis("J45", "Астма", "Аллергическая");
            
            var diagnoses = service.GetAllDiagnoses();
            Assert.That(diagnoses.Count, Is.EqualTo(1));
            Assert.That(diagnoses[0].MkbCode, Is.EqualTo("J45"));
        }

        [Test]
        public void AddDoctor_Valid_AddsDoctor()
        {
            service.AddDoctor("Смирнова О.В.", "Терапевт", 101);
            
            var doctors = service.GetAllDoctors();
            Assert.That(doctors.Count, Is.EqualTo(1));
            Assert.That(doctors[0].Specialization, Is.EqualTo("Терапевт"));
        }

        [Test]
        public void CreatePrescription_Valid_ReturnsPrescription()
        {
            var prescription = service.CreatePrescription(
                patientId: 3,
                doctorId: 2,
                medicines: "Амоксициллин",
                dosage: "500 мг 3 раза в день",
                validDays: 7
            );
            
            Assert.That(prescription, Is.Not.Null);
            Assert.That(prescription.PatientId, Is.EqualTo(3));
            Assert.That(prescription.DoctorId, Is.EqualTo(2));
            Assert.That(prescription.ValidUntil, Is.GreaterThan(DateTime.Now));
        }

        [Test]
        public void CreateRequest_Valid_CreatesPendingRequest()
        {
            var request = service.CreateRequest(
                patientId: 3,
                desiredDoctorId: 2,
                desiredDate: DateTime.Today.AddDays(5)
            );
            
            Assert.That(request, Is.Not.Null);
            Assert.That(request.Status, Is.EqualTo(RequestStatus.Pending));
        }

        [Test]
        public void ProcessRequest_Approve_ChangesStatusToApproved()
        {
            var request = service.CreateRequest(3, 2, DateTime.Today.AddDays(1));
            
            service.ProcessRequest(request.Id, approve: true);
            
            var updated = service.GetRequestsByPatient(3).First(r => r.Id == request.Id);
            Assert.That(updated.Status, Is.EqualTo(RequestStatus.Approved));
        }
    }
}