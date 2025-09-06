using Exam.Data;
using Exam.Models;
using Microsoft.EntityFrameworkCore;

namespace Exam
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Запуск приложения...");

            using (var context = new ApplicationContext())
            {
                Console.WriteLine("База данных создана/пересоздана");

                Console.WriteLine("Добавление тестовых данных...");
                AddTestData(context);

                Console.WriteLine("Выполнение запросов...");
                ExecuteQueries(context);

                Console.WriteLine("Работа с дисциплинами...");
                WorkWithSubjects(context);

                Console.WriteLine("Готово! Нажмите любую клавишу для выхода...");
                Console.ReadKey();
            }
        }

        static void AddTestData(ApplicationContext context)
        {
            var building1 = new Building { Name = "Главный корпус" };
            var building2 = new Building { Name = "Второй корпус" };
            context.Buildings.AddRange(building1, building2);
            context.SaveChanges();

            var faculty1 = new Faculty { Name = "Computer Science" };
            var faculty2 = new Faculty { Name = "Software Development" };
            context.Faculties.AddRange(faculty1, faculty2);
            context.SaveChanges();

            var department1 = new Department
            {
                Name = "Software Development",
                Financing = 150000,
                BuildingId = 1,
                FacultyId = 2
            };
            var department2 = new Department
            {
                Name = "Computer Science",
                Financing = 80000,
                BuildingId = 1,
                FacultyId = 1
            };
            context.Departments.AddRange(department1, department2);
            context.SaveChanges();

            var group1 = new Group { Name = "D221", Year = 4, DepartmentId = 1 };
            var group2 = new Group { Name = "D222", Year = 5, DepartmentId = 1 };
            var group3 = new Group { Name = "C101", Year = 5, DepartmentId = 2 };
            context.Groups.AddRange(group1, group2, group3);
            context.SaveChanges();

            var student1 = new Student { FirstName = "Иван", LastName = "Иванов", Rating = 85, GroupId = 1 };
            var student2 = new Student { FirstName = "Петр", LastName = "Петров", Rating = 90, GroupId = 1 };
            var student3 = new Student { FirstName = "Сидор", LastName = "Сидоров", Rating = 75, GroupId = 2 };
            var student4 = new Student { FirstName = "Анна", LastName = "Смирнова", Rating = 95, GroupId = 2 };
            var student5 = new Student { FirstName = "Ольга", LastName = "Кузнецова", Rating = 70, GroupId = 3 };
            context.Students.AddRange(student1, student2, student3, student4, student5);
            context.SaveChanges();

            var teacher1 = new Teacher { FirstName = "Алексей", LastName = "Смирнов", Salary = 50000, IsProfessor = true };
            var teacher2 = new Teacher { FirstName = "Дмитрий", LastName = "Кузнецов", Salary = 40000, IsProfessor = false };
            var teacher3 = new Teacher { FirstName = "Мария", LastName = "Иванова", Salary = 60000, IsProfessor = true };
            context.Teachers.AddRange(teacher1, teacher2, teacher3);
            context.SaveChanges();

            var subject1 = new Subject { Name = "Базы данных" };
            var subject2 = new Subject { Name = "Программирование" };
            var subject3 = new Subject { Name = "Математика" };
            context.Subjects.AddRange(subject1, subject2, subject3);
            context.SaveChanges();

            var lectures = new List<Lecture>();
            for (int i = 1; i <= 15; i++)
            {
                lectures.Add(new Lecture
                {
                    Date = DateTime.Now.AddDays(i),
                    WeekNumber = 1,
                    SubjectId = 1,
                    TeacherId = 1,
                    GroupId = 2
                });
            }
            for (int i = 1; i <= 5; i++)
            {
                lectures.Add(new Lecture
                {
                    Date = DateTime.Now.AddDays(i),
                    WeekNumber = 1,
                    SubjectId = 2,
                    TeacherId = 2,
                    GroupId = 1
                });
            }
            context.Lectures.AddRange(lectures);
            context.SaveChanges();

            var curator1 = new Curator { FirstName = "Мария", LastName = "Иванова" };
            var curator2 = new Curator { FirstName = "Ольга", LastName = "Петрова" };
            var curator3 = new Curator { FirstName = "Сергей", LastName = "Сидоров" };
            context.Curators.AddRange(curator1, curator2, curator3);
            context.SaveChanges();

            var groupCurators = new List<GroupCurator>
            {
                new GroupCurator { GroupId = 1, CuratorId = 1 },
                new GroupCurator { GroupId = 1, CuratorId = 2 },
                new GroupCurator { GroupId = 2, CuratorId = 1 },
                new GroupCurator { GroupId = 3, CuratorId = 3 }
            };
            context.GroupCurators.AddRange(groupCurators);
            context.SaveChanges();

            Console.WriteLine("Тестовые данные добавлены");
        }

        static void ExecuteQueries(ApplicationContext context)
        {
            Console.WriteLine("\nВывести номера корпусов, если суммарный фонд финансирования расположенных в них кафедр превышает 100000:");
            var buildings = context.Buildings
                .Where(b => b.Departments != null && b.Departments.Sum(d => d.Financing) > 100000)
                .Select(b => b.Name);
            foreach (var building in buildings)
            {
                Console.WriteLine(building);
            }

            Console.WriteLine("\n1. Вывести названия групп 5-го курса кафедры «Software Development», которые имеют более 10 пар в первую неделю:");
            var groupsQuery1 = context.Groups
                .Include(g => g.Department)
                .Include(g => g.Lectures)
                .Where(g => g.Year == 5 &&
                           g.Department != null &&
                           g.Department.Name == "Software Development" &&
                           g.Lectures != null &&
                           g.Lectures.Count(l => l.WeekNumber == 1) > 10)
                .Select(g => g.Name);
            foreach (var group in groupsQuery1)
            {
                Console.WriteLine(group);
            }

            Console.WriteLine("\n2. Вывести названия групп, имеющих рейтинг больше, чем рейтинг группы «D221»:");
            var groupD221 = context.Groups.FirstOrDefault(g => g.Name == "D221");
            if (groupD221 != null)
            {
                var avgRatingD221 = context.Students
                    .Where(s => s.GroupId == groupD221.Id)
                    .Average(s => (double?)s.Rating) ?? 0;

                var groupsQuery2 = context.Groups
                    .Include(g => g.Students)
                    .Where(g => g.Students != null && g.Students.Any() && g.Students.Average(s => s.Rating) > avgRatingD221)
                    .Select(g => g.Name);
                foreach (var group in groupsQuery2)
                {
                    Console.WriteLine(group);
                }
            }

            Console.WriteLine("\n3. Вывести фамилии и имена преподавателей, ставка которых выше средней ставки профессоров:");
            var avgProfessorSalary = context.Teachers
                .Where(t => t.IsProfessor)
                .Average(t => (double?)t.Salary) ?? 0;

            var teachersQuery = context.Teachers
                .Where(t => t.Salary > (decimal)avgProfessorSalary)
                .Select(t => $"{t.LastName} {t.FirstName}");
            foreach (var teacher in teachersQuery)
            {
                Console.WriteLine(teacher);
            }

            Console.WriteLine("\n4. Вывести названия групп, у которых больше одного куратора:");
            var groupsQuery4 = context.Groups
                .Include(g => g.GroupCurators)
                .Where(g => g.GroupCurators != null && g.GroupCurators.Count > 1)
                .Select(g => g.Name);
            foreach (var group in groupsQuery4)
            {
                Console.WriteLine(group);
            }

            Console.WriteLine("\n5. Вывести названия групп, имеющих рейтинг меньше, чем минимальный рейтинг групп 5-го курса:");
            var fifthYearGroups = context.Groups
                .Where(g => g.Year == 5)
                .Select(g => g.Id)
                .ToList();

            var minFifthYearRating = context.Students
                .Where(s => fifthYearGroups.Contains(s.GroupId))
                .Min(s => (int?)s.Rating) ?? 0;

            var groupsQuery5 = context.Groups
                .Include(g => g.Students)
                .Where(g => g.Students != null && g.Students.Any() && g.Students.Average(s => s.Rating) < minFifthYearRating)
                .Select(g => g.Name);
            foreach (var group in groupsQuery5)
            {
                Console.WriteLine(group);
            }

            Console.WriteLine("\n6. Вывести названия факультетов, суммарный фонд финансирования кафедр которых больше суммарного фонда финансирования кафедр факультета «Computer Science»:");
            var csFacultyFund = context.Departments
                .Include(d => d.Faculty)
                .Where(d => d.Faculty != null && d.Faculty.Name == "Computer Science")
                .Sum(d => (decimal?)d.Financing) ?? 0;

            var facultiesQuery = context.Faculties
                .Include(f => f.Departments)
                .Where(f => f.Departments != null && f.Departments.Sum(d => d.Financing) > csFacultyFund)
                .Select(f => f.Name);
            foreach (var faculty in facultiesQuery)
            {
                Console.WriteLine(faculty);
            }

            Console.WriteLine("\n7. Вывести названия дисциплин и полные имена преподавателей, читающих наибольшее количество лекций по ним:");
            var subjectLectureCounts = context.Subjects
                .Include(s => s.Lectures!)
                .ThenInclude(l => l.Teacher)
                .Select(s => new
                {
                    SubjectName = s.Name,
                    TeacherLectures = s.Lectures != null
                        ? s.Lectures
                            .Where(l => l.Teacher != null)
                            .GroupBy(l => l.Teacher)
                            .Select(g => new
                            {
                                TeacherName = $"{g.Key!.LastName} {g.Key.FirstName}",
                                LectureCount = g.Count()
                            })
                            .OrderByDescending(x => x.LectureCount)
                            .FirstOrDefault()
                        : null
                })
                .ToList();

            foreach (var item in subjectLectureCounts)
            {
                if (item.TeacherLectures != null)
                {
                    Console.WriteLine($"{item.SubjectName}: {item.TeacherLectures.TeacherName} ({item.TeacherLectures.LectureCount} лекций)");
                }
            }

            Console.WriteLine("\n8. Вывести название дисциплины, по которому читается меньше всего лекций:");
            var subjectWithMinLectures = context.Subjects
                .Include(s => s.Lectures)
                .Where(s => s.Lectures != null)
                .OrderBy(s => s.Lectures!.Count)
                .Select(s => s.Name)
                .FirstOrDefault();
            Console.WriteLine(subjectWithMinLectures ?? "Нет данных");

            Console.WriteLine("\n9. Вывести количество студентов и читаемых дисциплин на кафедре «Software Development»:");
            var sdDepartment = context.Departments.FirstOrDefault(d => d.Name == "Software Development");
            if (sdDepartment != null)
            {
                var studentCount = context.Students
                    .Count(s => s.Group != null && s.Group.DepartmentId == sdDepartment.Id);

                var subjectCount = context.Lectures
                    .Include(l => l.Group)
                    .Where(l => l.Group != null && l.Group.DepartmentId == sdDepartment.Id)
                    .Select(l => l.SubjectId)
                    .Distinct()
                    .Count();

                Console.WriteLine($"Студентов: {studentCount}, Дисциплин: {subjectCount}");
            }
        }

        static void WorkWithSubjects(ApplicationContext context)
        {
            Console.WriteLine("\n10. Выполнение операций с дисциплинами:");

            var newSubject = new Subject { Name = "Новая дисциплина" };
            context.Subjects.Add(newSubject);
            context.SaveChanges();
            Console.WriteLine($"Добавлена дисциплина: {newSubject.Name}");

            var subjectToUpdate = context.Subjects.First(s => s.Name == "Новая дисциплина");
            subjectToUpdate.Name = "Обновленная дисциплина";
            context.SaveChanges();
            Console.WriteLine($"Дисциплина переименована: {subjectToUpdate.Name}");

            context.Database.ExecuteSqlRaw("DELETE FROM Subjects WHERE Name = 'Обновленная дисциплина'");
            Console.WriteLine("Дисциплина удалена");
        }
    }
}