public class EnrollmentService
{
    public EnrollmentRecord ProcessRegistration(Student? student, Course? course)
    {
        // Guard Clause 1: Student cannot be null
        if (student is null)
        {
            throw new ArgumentNullException(nameof(student), "Student cannot be null");
        }
        
        // Guard Clause 2: Course cannot be null
        if (course is null)
        {
            throw new ArgumentNullException(nameof(course), "Course cannot be null");
        }
        
        // Guard Clause 3: Course must have capacity
        if (course.EnrolledCount >= course.Capacity)
        {
            throw new InvalidOperationException(
                $"Course {course.Code} has reached maximum capacity of {course.Capacity}"
            );
        }
        
        // Switch expression for academic standing
        string standing = student.GPA switch
        {
            >= 3.5m => "Honors",
            >= 2.5m => "Good Standing",
            < 2.5m => "Academic Warning"
        };
        
        Console.WriteLine($"  {student.Name} is in {standing}");
        
        // Return new enrollment record
        return new EnrollmentRecord(student.Id, course.Code, DateTime.UtcNow);
    }
}