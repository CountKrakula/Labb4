using Labb4.Data;
using Labb4.Models;
using Microsoft.EntityFrameworkCore;

namespace Labb4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string choice = "";



            while (choice != "8")
            {
                Console.Clear();
                Console.WriteLine("1. Hämta alla studenter\n2. Hämta alla studenter i en viss klass\n3. Lägg till nya studenter\n4. Hämta personal\n5. Lägg till ny personal\n6. Antal lärare per avdelning\n7. Hämta all studentinformation" +
                    "\n8. Visa aktiva kurser\n9. Sätt betyg\n10. Avsluta");
                Console.WriteLine();
                Console.Write("Menyval (1-6): ");
                choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        // Hämta alla studenter
                        GetAllStudents();
                        break;

                    case "2":
                        // Hämta alla studenter i en viss klass
                        GetStudentsByClass();
                        break;

                    case "3":
                        // Lägg till nya studenter
                        AddStudent();
                        break;

                    case "4":
                        // Hämta personal
                        GetAllStaff();
                        break;

                    case "5":
                        // Lägg till ny personal
                        AddStaff();
                        break;

                    case "6":
                        // Antal lärare i avdelningen
                        TeachersPerDepartment();
                        break;

                    case "7":
                        // Hämta all information om studenter
                        AllStudentInformation();
                        break;

                     case "8":
                        ShowActiveCourses();
                        break;

                    case "9":
                        GradeStudent();
                        break;

                    case "10":
                        // Avsluta
                        Console.WriteLine("Programmet avslutas...");
                        break;

                    default:
                        Console.WriteLine("Ogiltigt val, försök igen.");
                        break;
                }
            }
        }

        static void GetAllStudents()
        {
            using var context = new GymnasieskolaDbContext();

            // Skapa lista av students 
            var students = context.Students.ToList();

            // Rensa rutan innan man visar studenter
            Console.Clear();

            Console.WriteLine("=== STUDENTLISTA ===");
            Console.WriteLine();

            Console.WriteLine("Sortera studenter:");
            Console.WriteLine("1. Förnamn (A–Ö)");
            Console.WriteLine("2. Förnamn (Ö–A)");
            Console.WriteLine("3. Efternamn (A–Ö)");
            Console.WriteLine("4. Efternamn (Ö–A)");
            Console.Write("Välj sortering (1–4): ");
            string sortOrder = Console.ReadLine();

            switch (sortOrder)
            {
                case "1":
                    students = students
                    .OrderBy(s => s.FirstName)
                   .ToList();
                    break;

                case "2":
                    students = students
                    .OrderByDescending(s => s.FirstName)
                   .ToList();
                    break;

                case "3":
                    students = students
                    .OrderBy(s => s.LastName)
                   .ToList();
                    break;

                case "4":
                    students = students
                    .OrderByDescending(s => s.LastName)
                   .ToList();
                    break;

                default:
                    Console.WriteLine("Ogiltigt val, försök igen.");
                    return;
            }


            foreach (var student in students)
            {

                // Flytta raden 3 steg till vänster för utrymme
                Console.WriteLine($"{student.StudentId,-3} {student.FirstName} {student.LastName}");
            }

            Console.WriteLine("\nTryck på valfri tangent för att fortsätta...");
            Console.ReadKey();
        }

        static void GetStudentsByClass()
        {
            using var context = new GymnasieskolaDbContext();

            // Skapa lista av klasser 
            var classes = context.Classes.ToList();

            Console.Clear();

            Console.WriteLine("=== KLASSLISTA ===");
            Console.WriteLine();

            // Skriv ut listan av klasser
            foreach (var studentClass in classes)
            {
                Console.WriteLine($"Klass-ID: {studentClass.ClassId,-3} {studentClass.ClassName}");
            }

            Console.WriteLine();
            Console.Write("Ange klass-ID för att visa studenter i klassen: ");
            if (int.TryParse(Console.ReadLine(), out int classId))
            {
                var classList = context.Students
                    .Where(c => c.ClassId == classId)
                    .ToList();

                foreach (var student in classList)
                {
                    Console.WriteLine($"{student.StudentId,-3} {student.FirstName} {student.LastName}");
                }
            }
            else
            {
                Console.WriteLine("Ogiltigt klass-ID.");
            }

            Console.WriteLine("\nTryck på valfri tangent för att fortsätta...");
            Console.ReadKey();

        }

        static void AddStudent()
        {
            using var context = new GymnasieskolaDbContext();
            Console.Clear();

            Console.WriteLine("=== SKAPA STUDENT ===\n");

            Console.Write("Skriv studentens förnamn: ");
            string firstName = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(firstName)) return;

            Console.Write("\nSkriv studentens efternamn: ");
            string lastName = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(lastName)) return;

            Console.Write("\nSkriv studentens personnummer: ");
            string personNummer = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(personNummer)) return;

            var classes = context.Classes.ToList();

            Console.Clear();
            Console.WriteLine("=== KLASSLISTA ===\n");

            foreach (var studentClass in classes)
            {
                Console.WriteLine($"{studentClass.ClassId,-3} {studentClass.ClassName}");
            }

            Console.Write("\nVälj klass-ID: ");
            if (!int.TryParse(Console.ReadLine(), out int classId))
            {
                Console.WriteLine("Ogiltigt klass-ID.");
                Console.ReadKey();
                return;
            }

            var newStudent = new Student
            {
                FirstName = firstName,
                LastName = lastName,
                PersonNummer = personNummer,
                ClassId = classId
            };

            context.Students.Add(newStudent);
            context.SaveChanges();

            Console.WriteLine("\nStudenten har lagts till.");
            Console.ReadKey();
        }

        static void GetAllStaff()
        {
            using var context = new GymnasieskolaDbContext();

            // Skapa lista av personal 
            var staff = context.Staff.ToList();

            // Rensa rutan innan man visar studenter
            Console.Clear();

            Console.WriteLine("=== PERSONAL ===");
            Console.WriteLine();

            // Skriv ut listan av studenter
            foreach (var staffMember in staff)
            {

                // Flytta raden 3 steg till vänster för utrymme
                Console.WriteLine($"{staffMember.StaffId,-3} {staffMember.FirstName} {staffMember.LastName} {staffMember.Role}");
            }

            Console.WriteLine("\nTryck på valfri tangent för att fortsätta...");
            Console.ReadKey();
        }

        static void AddStaff()
        {
            using var context = new GymnasieskolaDbContext();
            Console.Clear();

            Console.WriteLine("=== LÄGG TILL PERSONAL ===\n");

            Console.Write("\nSkriv den anställdas förnamn: ");
            string firstName = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(firstName)) return;

            Console.Write("\nSkriv den anställdas efternamn: ");
            string lastName = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(lastName)) return;

            Console.Write("\nSkriv den anställdas roll: ");
            string role = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(role)) return;


            var newStaff = new Staff
            {
                FirstName = firstName,
                LastName = lastName,
                Role = role,

            };

            context.Staff.Add(newStaff);
            context.SaveChanges();

            Console.WriteLine("\nPersonal har lagts till.");
            Console.ReadKey();
        }

        static void TeachersPerDepartment()
        {
            using var context = new GymnasieskolaDbContext();
            Console.Clear();

            Console.WriteLine("=== ANTAL LÄRARE ===\n");

            var staff = context.Staff.ToList();
            int teacherCount = 0;

            foreach (var teacher in staff)
            {
                if (teacher.Role == "Teacher")
                {
                    teacherCount += 1;
                }
            }


            // LINQ lösning från ChatGPT har inte lagts till, då vi inte har gått igenom Count ännu och det kändes som fusk
            // int teacherCount = context.Staff.Count(s => s.Role == "Teacher");


            Console.WriteLine($"Det finns {teacherCount} lärare i läraravdelningen");
            Console.WriteLine("\nTryck på valfri tangent för att fortsätta...");
            Console.ReadKey();
        }

        static void AllStudentInformation()
        {
            using var context = new GymnasieskolaDbContext();


            Console.Clear();
            Console.WriteLine("=== STUDENTINFORMATION ===");

            var students = context.Students
                .Include(s => s.Class)
                .Include(s => s.Grades)
                // ThenInclude används för att hämta relaterad data som ligger ett steg längre bort i relationen.
                // Här: Student → Grades → Course (Course nås via Grades, inte direkt från Student)
                .ThenInclude(g => g.Course) 
                .ToList();

            foreach (var student in students)
            {
                Console.WriteLine($"{student.FirstName} {student.LastName}");
                Console.WriteLine($"Klass: {student.Class.ClassName}");

                //Nästlad foreach pga ThenInclude och Course hämtas från Grades
                foreach (var grade in student.Grades)
                {
                    Console.WriteLine($"Kurs: {grade.Course.CourseName} | Betyg: {grade.GradeValue}");
                }

                Console.WriteLine();
            }

            Console.WriteLine("Tryck på valfri tangent för att fortsätta...");
            Console.ReadKey();

        }

        static void ShowActiveCourses()
        {
            using var context = new GymnasieskolaDbContext();

            Console.Clear();
            Console.WriteLine("=== AKTIVA KURSER ===");

            // Any() kontrollerar om kursen har minst ett betyg (dvs om samlingen Grades inte är tom)
            var courses = context.Courses.Where(c => c.Grades.Any()).ToList();

            foreach (var c in courses)
            {
                Console.WriteLine($"{c.CourseName}");
            }

        }

        static void GradeStudent()
        {
            using var context = new GymnasieskolaDbContext();

            // Visa studenter
            Console.Clear();
            Console.WriteLine("=== STUDENTER ===");
            var students = context.Students.ToList();
            foreach (var s in students)
                Console.WriteLine($"{s.StudentId} {s.FirstName} {s.LastName}");

            Console.Write("\nVälj student-ID: ");
            int studentId = int.Parse(Console.ReadLine());

            // Visa kurser
            Console.Clear();
            Console.WriteLine("=== KURSER ===");
            var courses = context.Courses.ToList();
            foreach (var c in courses)
                Console.WriteLine($"{c.CourseId} {c.CourseName}");

            Console.Write("\nVälj kurs-ID: ");
            int courseId = int.Parse(Console.ReadLine());

            Console.Write("Sätt betyg (1–5): ");
            int gradeValue = int.Parse(Console.ReadLine());

            // Startar en transaktion så att alla databasändringar sparas tillsammans eller rullas tillbaka vid fel
            using var transaction = context.Database.BeginTransaction();

            // Försöker spara betyget i databasen
            try
            {
                var grade = new Grade
                {
                    StudentId = studentId,
                    CourseId = courseId,
                    // Hämtar lärarens ID för den valda kursen (FirstOrDefault returnerar kursen eller null om den inte finns)
                    TeacherId = courses.FirstOrDefault(c => c.CourseId == courseId).TeacherId,
                    GradeValue = gradeValue
                };

                context.Grades.Add(grade);
                // Skriver ändringarna till databasen inom transaktionen, men gör dem inte permanenta ännu
                context.SaveChanges();
                // Sparar alla ändringar permanent i databasen
                transaction.Commit();

                Console.WriteLine("Betyget har sparats.");
            }
            // Fångar eventuella fel som uppstår under sparandet
            catch
            {
                // Ångrar alla ändringar om något går fel
                transaction.Rollback();
                Console.WriteLine("Något gick fel. Inget sparades.");
            }

            Console.WriteLine("Tryck på valfri tangent för att fortsätta...");
            Console.ReadKey();
        }


    }
}


