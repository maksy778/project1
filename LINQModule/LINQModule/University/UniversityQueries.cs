using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQModule.University
{
    public class UniversityQueries
    {
        // 1. Знайти студентів певної групи
        public static List<Student> FindByGroup(
            List<Student> students, string group)
        {
            return students
                .Where(s => s.GroupName == group)
                .ToList();
        }

        // 2. Знайти курси з потрібною кількістю кредитів
        public static List<Course> FindByCredits(
            List<Course> courses, int credits)
        {
            return courses
                .Where(c => c.Credits == credits)
                .ToList();
        }

        // 3. Відсортувати курси за назвою
        public static List<Course> SortByTitle(List<Course> courses)
        {
            return courses
                .OrderBy(c => c.Title)
                .ToList();
        }

        // 4. Знайти три курси з найбільшою кількістю кредитів
        public static List<Course> TopThreeCourses(List<Course> courses)
        {
            return courses
                .OrderByDescending(c => c.Credits)
                .Take(3)
                .ToList();
        }

        // 5. Порахувати кількість студентів
        public static int CountStudents(List<Student> students)
        {
            return students.Count();
        }

        // 6. Знайти середню оцінку
        public static double AverageGrade(List<Enrollment> enrollments)
        {
            var grades = enrollments
                .Where(e => e.Grade.HasValue)
                .Select(e => e.Grade.Value);

            if (!grades.Any())
                return 0;

            return grades.Average();
        }

        // 7. Порахувати кількість студентів у кожній групі
        public static List<string> CountByGroup(List<Student> students)
        {
            return students
                .GroupBy(s => s.GroupName)
                .Select(g => g.Key + ": " + g.Count())
                .ToList();
        }

        // 8. Знайти записи певного студента на курси
        public static List<Enrollment> FindStudentCourses(
            List<Enrollment> enrollments, int studentId)
        {
            return enrollments
                .Where(e => e.StudentId == studentId)
                .ToList();
        }
    }
}
{
    class UniversityQueries
    {
    }
}
