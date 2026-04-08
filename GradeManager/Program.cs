namespace GradeManager
{
    class Program
    {
        static void Main()
        {
            // Step 1: Create collection — use index as key, grade as value
            var grades = new List<int> { 85, 92, 78, 95, 88, 70, 100, 65 };

            // Step 2: Print collection, Count, First, Last
            Console.WriteLine("Grades: " + string.Join(", ", grades));
            Console.WriteLine($"Count: {grades.Count}");
            Console.WriteLine($"First: {grades.First()}");
            Console.WriteLine($"Last:  {grades.Last()}");

            // Step 3: Sort ascending then print
            grades.Sort();
            Console.WriteLine("\nSorted: " + string.Join(", ", grades));

            // Step 4: First grade above 90
            int firstAbove90 = grades.First(g => g > 90);
            Console.WriteLine($"\nFirst grade above 90: {firstAbove90}");

            // Step 5: All grades below 75 (failing)
            List<int> failing = grades.Where(g => g < 75).ToList();
            Console.WriteLine("Failing grades: " + string.Join(", ", failing));

            // Step 6: Remove all failing grades
            grades.RemoveAll(g => g < 75);
            Console.WriteLine("After removing failing: " + string.Join(", ", grades));

            // Step 7: Check if any grade equals 100
            bool hasHundred = grades.Any(g => g == 100);
            Console.WriteLine($"Has grade 100: {hasHundred}");

            // Step 8: Convert each grade to "Grade: X" string
            List<string> gradeLabels = grades.Select(g => $"Grade: {g}").ToList();
            gradeLabels.ForEach(Console.WriteLine);
        }
    }
}

