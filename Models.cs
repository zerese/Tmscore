using System;
using System.Collections.Generic;

// Student class
public class Student
{
    public string? Id { get; set; }
    public string? Name { get; set; }
    public int Age { get; set; }
    public decimal GPA { get; set; }
}

// Course class
public class Course
{
    public string? Code { get; set; }
    public string? Title { get; set; }
    public int Capacity { get; set; }
    public int EnrolledCount { get; set; } = 0;
}

// EnrollmentRecord record
public record EnrollmentRecord(string StudentId, string CourseCode, DateTime EnrollmentDate);

// Custom Exceptions for Session 3
public class TmsDatabaseException : Exception 
{ 
    public string Operation { get; }
    
    public TmsDatabaseException(string operation, string message) 
        : base(message)
    { 
        Operation = operation; 
    }
    
    public TmsDatabaseException(string operation, string message, Exception innerException) 
        : base(message, innerException)
    { 
        Operation = operation; 
    }
}

public class CapacityReachedException : InvalidOperationException 
{ 
    public string CourseCode { get; }
    
    public CapacityReachedException(string courseCode) 
        : base($"Course {courseCode} has reached maximum capacity.")
    { 
        CourseCode = courseCode; 
    }
    
    public CapacityReachedException(string courseCode, string message) 
        : base(message)
    { 
        CourseCode = courseCode; 
    }
}