// ========== RECORDS (Immutable Data) ==========
public record EnrollmentRecord(string StudentId, string CourseCode, DateTime EnrolledAt);

// ========== INTERFACES (Contracts) ==========
public interface IGradable
{
    string Title { get; }
    decimal CalculateGrade();
}

// ========== CLASSES ==========
public class Course
{
    public required string Code { get; init; }
    public required string Title { get; set; }
    
    private int _capacity;
    public int Capacity
    {
        get => _capacity;
        set
        {
            if (value <= 0)
                throw new ArgumentOutOfRangeException(nameof(value), "Capacity must be greater than zero.");
            _capacity = value;
        }
    }
    
    public int EnrolledCount { get; set; }
}

public class Student
{
    public required string Id { get; init; }
    public required string Name { get; set; }
    
    private int _age;
    public int Age
    {
        get => _age;
        set
        {
            if (value < 16 || value > 100)
                throw new ArgumentOutOfRangeException(nameof(value), "Age must be between 16 and 100.");
            _age = value;
        }
    }
    
    private decimal _gpa;
    public decimal GPA
    {
        get => _gpa;
        set
        {
            if (value < 0.0m || value > 4.0m)
                throw new ArgumentOutOfRangeException(nameof(value), "GPA must be between 0.0 and 4.0.");
            _gpa = value;
        }
    }
}

// ========== IGradable IMPLEMENTATIONS ==========
public class Quiz : IGradable
{
    public required string Title { get; init; }
    public required int CorrectAnswers { get; init; }
    public required int TotalQuestions { get; init; }
    
    public decimal CalculateGrade()
    {
        if (TotalQuestions == 0) return 0m;
        return (decimal)CorrectAnswers / TotalQuestions * 100m;
    }
}

public class LabAssignment : IGradable
{
    public required string Title { get; init; }
    public required decimal FunctionalityScore { get; init; }
    public required decimal CodeQualityScore { get; init; }
    
    public decimal CalculateGrade()
    {
        return (FunctionalityScore * 0.7m) + (CodeQualityScore * 0.3m);
    }
}