// File: AttendanceRecord.cs

// public: a keyword that makes the class accessible from other parts of the program.
// class: a keyword to declare a class.
// AttendanceRecord: the name we give to our blueprint.
public class AttendanceRecord
{
    // A "property" to store the Employee's ID. 'string' is for text.
    // { get; set; } allows us to get and set the value of this property.
    public string EmployeeId { get; set; }

    // A "property" to store the date. 'DateTime' is a special type for dates and times.
    public DateTime Date { get; set; }

    // A "property" to store the hours worked. 'double' is for numbers that can have decimal points.
    public double HoursWorked { get; set; }
}