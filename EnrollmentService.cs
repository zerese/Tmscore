using System;

public class EnrollmentService
{
    public EnrollmentRecord ProcessRegistration(Student student, Course course)
    {
        if (student == null)
            throw new ArgumentNullException(nameof(student), "Student cannot be null");
        
        if (course == null)
            throw new ArgumentNullException(nameof(course), "Course cannot be null");
        
        // Fixed: Add discard operator _ to use switch expression as statement
        _ = (course.EnrolledCount, course.Capacity) switch
        {
            (var enrolled, var capacity) when enrolled >= capacity 
                => throw new CapacityReachedException(course.Code ?? "Unknown"),
            _ => true
        };
        
        return new EnrollmentRecord(student.Id ?? "Unknown", course.Code ?? "Unknown", DateTime.Now);
    }
}