using NUnit.Framework;
using PolyclinicLibrary;  
using System;
using System.Collections.Generic;

namespace PolyclinicLibrary.Tests  
{
    public static class TestData
    {
        public static IEnumerable<TestCaseData> ValidAuthCredentials
        {
            get
            {
                yield return new TestCaseData("admin", "admin123", UserRole.Admin, "Иванов Иван Иванович");
                yield return new TestCaseData("doctor1", "doc123", UserRole.Doctor, "Петрова Анна Сергеевна");
                yield return new TestCaseData("patient1", "pat123", UserRole.Patient, "Сидоров Петр Алексеевич");
            }
        }
    }
}