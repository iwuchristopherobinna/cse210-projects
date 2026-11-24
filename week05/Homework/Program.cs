Assignment assignment = new Assignment("Samuel Bennett", "Multiplication");

Console.WriteLine(assignment.GetSummary());

Console.WriteLine();

MathAssignment math = new MathAssignment(
    "Roberto Rodriguez",
    "Fractions",
    "Section 7.3",
    "8-19"
);

Console.WriteLine(math.GetSummary());
Console.WriteLine(math.GetHomeworkList());

Console.WriteLine();

WritingAssignment writing = new WritingAssignment(
    "Mary Smith",
    "English",
    "The Causes of World War II"
);

Console.WriteLine(writing.GetSummary());
Console.WriteLine(writing.GetWritingInformation());