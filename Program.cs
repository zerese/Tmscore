// ============================================
// M1 LAB SESSION 2 - Query and Classification
// ============================================

Console.WriteLine("=".Repeat(60));
Console.WriteLine("M1 Lab Session 2: Query and Classification");
Console.WriteLine("=".Repeat(60));

// ========== EXERCISE 4: Guard Clauses & Pattern Matching ==========
Console.WriteLine("\n--- Exercise 4: Guard Clauses & Pattern Matching ---");

var service = new EnrollmentService();

// Test 1: Valid registration
Console.WriteLine("\nTest 1: Valid registration");
var validStudent = new Student 
{ 
    Id = "S1", 
    Name = "Abeba", 
    Age = 20, 
    GPA = 3.8m 
};
var validCourse = new Course 
{ 
    Code = "CS-401", 
    Title = "Advanced C#", 
    Capacity = 30,
    EnrolledCount = 0
};
var result = service.ProcessRegistration(validStudent, validCourse);
Console.WriteLine($"  Enrolled: {result.StudentId} in {result.CourseCode}");

// Test 2: Null student should throw
Console.WriteLine("\nTest 2: Null student");
try
{
    service.ProcessRegistration(null, validCourse);
}
catch (ArgumentNullException ex)
{
    Console.WriteLine($"  Guard caught: {ex.ParamName}");
}

// Test 3: Full course should throw
Console.WriteLine("\nTest 3: Full course");
var fullCourse = new Course 
{ 
    Code = "CS-402", 
    Title = "Full Course", 
    Capacity = 1,
    EnrolledCount = 1
};
try
{
    service.ProcessRegistration(validStudent, fullCourse);
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"  Business rule: {ex.Message}");
}

// ========== EXERCISE 5: Collections & LINQ ==========
Console.WriteLine("\n--- Exercise 5: Collections & LINQ ---");

// Student data (C# 12+ Collection Expressions)
List<Student> students = 
[
    new Student { Id = "S1", Name = "Abeba", Age = 22, GPA = 3.8m },
    new Student { Id = "S2", Name = "Kidane", Age = 21, GPA = 2.4m },
    new Student { Id = "S3", Name = "Dawit", Age = 20, GPA = 3.1m },
    new Student { Id = "S4", Name = "Sara", Age = 23, GPA = 3.9m },
    new Student { Id = "S5", Name = "Frehiwot", Age = 19, GPA = 2.0m },
    new Student { Id = "S6", Name = "Yonas", Age = 24, GPA = 3.5m },
    new Student { Id = "S7", Name = "Meron", Age = 22, GPA = 1.8m },
    new Student { Id = "S8", Name = "Tesfaye", Age = 21, GPA = 2.9m }
];

// Step 2: Build the Honors Leaderboard
Console.WriteLine("\n--- Honors Leaderboard ---");

var leaderboard = students
    .Where(s => s.GPA >= 3.5m)           // TODO 1: Filter Honors students
    .OrderByDescending(s => s.GPA)       // TODO 2: Sort by GPA descending
    .Select(s => s.Name)                 // TODO 3: Project to Name only
    .ToList();                           // TODO 4: Materialize to List

Console.WriteLine($"Found {leaderboard.Count} Honors Students:");
foreach (var name in leaderboard)
{
    Console.WriteLine($"  - {name}");
}

// Step 3: Class Average
Console.WriteLine("\n--- Class Average ---");

decimal averageGpa = students.Average(s => s.GPA);  // TODO 5: Calculate average
Console.WriteLine($"Class Average GPA: {averageGpa:F2}");

// Step 4: Group by Academic Standing
Console.WriteLine("\n--- Academic Standing Report ---");

var standingGroups = students.GroupBy(s => s.GPA switch
{
    >= 3.5m => "Honors",
    >= 2.5m => "Good Standing",
    >= 2.0m => "Probation",
    < 2.0m => "Academic Warning"
});

foreach (var group in standingGroups)
{
    Console.WriteLine($"\n{group.Key} ({group.Count()}):");
    foreach (var s in group.OrderByDescending(x => x.GPA))
    {
        Console.WriteLine($"  {s.Name} GPA: {s.GPA:F2}");
    }
}

// Step 5: Collection Expressions with Spread Operator
Console.WriteLine("\n--- Collection Expressions ---");

string[] backendCourses = ["C#", "ASP.NET Core"];
string[] frontendCourses = ["TypeScript", "Angular"];

// TODO 7: Use spread operator (..) to merge arrays
string[] allCourses = [.. backendCourses, .. frontendCourses, "Capstone Project"];

Console.WriteLine($"Full curriculum: {string.Join(", ", allCourses)}");

// ========== ADDITIONAL LINQ DEMONSTRATIONS ==========
Console.WriteLine("\n--- Additional LINQ Queries ---");

// 1. Find all students with GPA > 3.0
var highAchievers = students.Where(s => s.GPA > 3.0m).ToList();
Console.WriteLine($"\nHigh Achievers (GPA > 3.0): {highAchievers.Count}");
foreach (var s in highAchievers)
{
    Console.WriteLine($"  {s.Name}: {s.GPA:F2}");
}

// 2. Find the highest GPA
var highestGpa = students.Max(s => s.GPA);
var topStudent = students.First(s => s.GPA == highestGpa);
Console.WriteLine($"\nTop Student: {topStudent.Name} with GPA {highestGpa:F2}");

// 3. Find the lowest GPA
var lowestGpa = students.Min(s => s.GPA);
var bottomStudent = students.First(s => s.GPA == lowestGpa);
Console.WriteLine($"\nNeeds Improvement: {bottomStudent.Name} with GPA {lowestGpa:F2}");

// 4. Count students by age range
var adultCount = students.Count(s => s.Age >= 18);
Console.WriteLine($"\nAdult students (18+): {adultCount}");

// 5. Sum of all GPAs (for verification)
var totalGpa = students.Sum(s => s.GPA);
Console.WriteLine($"Total GPA sum: {totalGpa:F2}");

// ========== SESSION 2 CHECKPOINT VERIFICATION ==========
Console.WriteLine("\n" + "=".Repeat(60));
Console.WriteLine("Session 2 Checkpoint Verification");
Console.WriteLine("=".Repeat(60));

bool checkpoint1 = false;
bool checkpoint2 = false;
bool checkpoint3 = false;

// Checkpoint 1: ProcessRegistration(null, course) throws ArgumentNullException
try
{
    service.ProcessRegistration(null, validCourse);
}
catch (ArgumentNullException ex) when (ex.ParamName == "student")
{
    checkpoint1 = true;
}

// Checkpoint 2: Honors leaderboard order: Sara (3.9), Abeba (3.8), Yonas (3.5)
var expectedOrder = new[] { "Sara", "Abeba", "Yonas" };
var actualOrder = leaderboard.ToArray();
checkpoint2 = actualOrder.SequenceEqual(expectedOrder);

// Checkpoint 3: Academic standing groups with correct counts
var expectedCounts = new Dictionary<string, int>
{
    ["Honors"] = 3,
    ["Good Standing"] = 2,
    ["Probation"] = 2,
    ["Academic Warning"] = 1
};

checkpoint3 = standingGroups.All(g => expectedCounts.ContainsKey(g.Key) && expectedCounts[g.Key] == g.Count());

Console.WriteLine($"\n✓ Checkpoint 1: Null student throws ArgumentNullException: {checkpoint1}");
Console.WriteLine($"✓ Checkpoint 2: Honors leaderboard order (Sara, Abeba, Yonas): {checkpoint2}");
Console.WriteLine($"✓ Checkpoint 3: Academic standing groups correct: {checkpoint3}");

if (checkpoint1 && checkpoint2 && checkpoint3)
{
    Console.WriteLine("\n✅ All Session 2 checkpoints passed!");
}
else
{
    Console.WriteLine("\n❌ Some checkpoints failed. Review the output above.");
}

Console.WriteLine("\n" + "=".Repeat(60));
Console.WriteLine("M1 Lab Session 2 Complete!");
Console.WriteLine("=".Repeat(60));

// Helper method for string repetition (C# doesn't have this built-in)
static class StringExtensions
{
    public static string Repeat(this string input, int count)
    {
        return new string(input[0], count);
    }
}