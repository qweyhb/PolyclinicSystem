using System;
using System.Linq;
using log4net;
using PolyclinicLibrary;

namespace PolyclinicApp
{
    class Program
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(Program));
        private static PolyclinicService service = new PolyclinicService();

        static void Main(string[] args)
        {
            log4net.Config.XmlConfigurator.Configure();
            log.Info("Запуск информационной системы «Поликлиника»");

            bool exit = false;
            while (!exit)
            {
                Console.Clear();
                Console.WriteLine("=== ИНФОРМАЦИОННАЯ СИСТЕМА «ПОЛИКЛИНИКА» ===");
                Console.WriteLine("1. Авторизация");
                Console.WriteLine("0. Выход");
                Console.Write("Выберите действие: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Authorize();
                        break;
                    case "0":
                        exit = true;
                        log.Info("Завершение работы системы");
                        break;
                    default:
                        log.Warn($"Выбрано неизвестное действие: {choice}");
                        break;
                }
            }
        }

        static void Authorize()
        {
            Console.Clear();
            Console.WriteLine("=== АВТОРИЗАЦИЯ ===");
            Console.Write("Логин: ");
            string login = Console.ReadLine();
            Console.Write("Пароль: ");
            string password = Console.ReadLine();

            log.Debug($"Попытка авторизации: login={login}");

            var user = service.Authenticate(login, password);

            if (user == null)
            {
                log.Warn($"Неудачная попытка авторизации: login={login}");
                Console.WriteLine("Неверный логин или пароль!");
                Console.ReadKey();
                return;
            }

            log.Info($"Успешная авторизация: пользователь {user.FullName}, роль {user.Role}");

            switch (user.Role)
            {
                case UserRole.Admin:
                    AdminMenu(user);
                    break;
                case UserRole.Doctor:
                    DoctorMenu(user);
                    break;
                case UserRole.Patient:
                    PatientMenu(user);
                    break;
            }
        }

        static void AdminMenu(User admin)
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                Console.WriteLine($"=== МЕНЮ АДМИНИСТРАТОРА ( {admin.FullName} ) ===");
                Console.WriteLine("1. Добавить диагноз");
                Console.WriteLine("2. Просмотреть диагнозы");
                Console.WriteLine("3. Добавить врача");
                Console.WriteLine("4. Просмотреть врачей");
                Console.WriteLine("0. Выйти в главное меню");
                Console.Write("Выберите действие: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Код по МКБ: ");
                        string mkb = Console.ReadLine();
                        Console.Write("Название диагноза: ");
                        string name = Console.ReadLine();
                        Console.Write("Описание: ");
                        string desc = Console.ReadLine();
                        service.AddDiagnosis(mkb, name, desc);
                        log.Info($"Администратор добавил диагноз: {name}");
                        Console.WriteLine("Диагноз добавлен!");
                        Console.ReadKey();
                        break;
                    case "2":
                        var diagnoses = service.GetAllDiagnoses();
                        Console.WriteLine("=== СПИСОК ДИАГНОЗОВ ===");
                        foreach (var d in diagnoses)
                        {
                            Console.WriteLine($"{d.Id}. {d.MkbCode} - {d.Name}");
                        }
                        Console.ReadKey();
                        break;
                    case "3":
                        Console.Write("ФИО врача: ");
                        string fio = Console.ReadLine();
                        Console.Write("Специализация: ");
                        string spec = Console.ReadLine();
                        Console.Write("Номер кабинета: ");
                        int cabinet = int.Parse(Console.ReadLine());
                        service.AddDoctor(fio, spec, cabinet);
                        log.Info($"Администратор добавил врача: {fio}");
                        Console.WriteLine("Врач добавлен!");
                        Console.ReadKey();
                        break;
                    case "4":
                        var doctors = service.GetAllDoctors();
                        Console.WriteLine("=== СПИСОК ВРАЧЕЙ ===");
                        foreach (var d in doctors)
                        {
                            Console.WriteLine($"{d.Id}. {d.FullName} - {d.Specialization}, каб.{d.CabinetNumber}");
                        }
                        Console.ReadKey();
                        break;
                    case "0":
                        back = true;
                        break;
                }
            }
        }

        static void DoctorMenu(User doctor)
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                Console.WriteLine($"=== МЕНЮ ВРАЧА ( {doctor.FullName} ) ===");
                Console.WriteLine("1. Выписать рецепт");
                Console.WriteLine("2. Просмотреть рецепты пациента");
                Console.WriteLine("3. Обработать заявки");
                Console.WriteLine("0. Выйти в главное меню");
                Console.Write("Выберите действие: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("ID пациента: ");
                        int patientId = int.Parse(Console.ReadLine());
                        Console.Write("Лекарства: ");
                        string medicines = Console.ReadLine();
                        Console.Write("Дозировка: ");
                        string dosage = Console.ReadLine();
                        Console.Write("Срок действия (дней): ");
                        int days = int.Parse(Console.ReadLine());

                        var prescription = service.CreatePrescription(patientId, doctor.Id, medicines, dosage, days);
                        log.Info($"Врач {doctor.FullName} выписал рецепт пациенту ID={patientId}");
                        Console.WriteLine($"Рецепт выписан! ID рецепта: {prescription.Id}");
                        Console.ReadKey();
                        break;
                    case "2":
                        Console.Write("ID пациента: ");
                        int pId = int.Parse(Console.ReadLine());
                        var prescriptions = service.GetPrescriptionsByPatient(pId);
                        Console.WriteLine("=== РЕЦЕПТЫ ===");
                        foreach (var p in prescriptions)
                        {
                            Console.WriteLine($"Рецепт #{p.Id}: {p.Medicines} ({p.Dosage}), действует до {p.ValidUntil.ToShortDateString()}");
                        }
                        Console.ReadKey();
                        break;
                    case "3":
                        Console.WriteLine("Обработка заявок (демонстрация)");
                        Console.ReadKey();
                        break;
                    case "0":
                        back = true;
                        break;
                }
            }
        }

        static void PatientMenu(User patient)
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                Console.WriteLine($"=== МЕНЮ ПАЦИЕНТА ( {patient.FullName} ) ===");
                Console.WriteLine("1. Подать заявку на приём");
                Console.WriteLine("2. Просмотреть свои заявки");
                Console.WriteLine("3. Назначить лечащего врача (система)");
                Console.WriteLine("0. Выйти в главное меню");
                Console.Write("Выберите действие: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        var doctors = service.GetAllDoctors();
                        Console.WriteLine("=== СПИСОК ВРАЧЕЙ ===");
                        foreach (var d in doctors)
                        {
                            Console.WriteLine($"{d.Id}. {d.FullName} - {d.Specialization}");
                        }
                        Console.Write("ID врача: ");
                        int doctorId = int.Parse(Console.ReadLine());
                        Console.Write("Дата приёма (гггг-мм-дд): ");
                        DateTime date = DateTime.Parse(Console.ReadLine());

                        var request = service.CreateRequest(patient.Id, doctorId, date);
                        log.Info($"Пациент {patient.FullName} подал заявку #{request.Id}");
                        Console.WriteLine($"Заявка #{request.Id} подана! Статус: {request.Status}");
                        Console.ReadKey();
                        break;
                    case "2":
                        var requests = service.GetRequestsByPatient(patient.Id);
                        Console.WriteLine("=== ВАШИ ЗАЯВКИ ===");
                        foreach (var r in requests)
                        {
                            Console.WriteLine($"Заявка #{r.Id}: врач ID={r.DesiredDoctorId}, дата={r.DesiredDate.ToShortDateString()}, статус={r.Status}");
                        }
                        Console.ReadKey();
                        break;
                    case "3":
                        Console.Write("ID желаемого врача: ");
                        int docId = int.Parse(Console.ReadLine());
                        service.AssignDoctorToPatient(patient.Id, docId);
                        log.Info($"Система назначила лечащего врача пациенту {patient.FullName}");
                        Console.WriteLine("Лечащий врач назначен!");
                        Console.ReadKey();
                        break;
                    case "0":
                        back = true;
                        break;
                }
            }
        }
    }
}