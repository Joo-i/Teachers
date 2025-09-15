namespace TeachersApp
{
    internal class ProgramBase
    {

        public static List<Teacher> Techers()
        {
            return new List<Teacher>
            {
                new() { Name = "Ali", Age = 35, Subject = "Math" },
                new() { Name = "Sara", Age = 29, Subject = "Physics" },
                new() { Name = "Omar", Age = 40, Subject = "Chemistry" },
                new() { Name = "Nour", Age = 32, Subject = "Biology" },
                new() { Name = "Hassan", Age = 45, Subject = "English" },
                new() { Name = "Mona", Age = 28, Subject = "History" },
                new() { Name = "Samir", Age = 38, Subject = "Geography" },
                new() { Name = "Laila", Age = 31, Subject = "Computer Science" },
                new() { Name = "Fadi", Age = 42, Subject = "Philosophy" },
                new() { Name = "Yasmin", Age = 27, Subject = "Art" },
                new() { Name = "Mahmoud", Age = 50, Subject = "Arabic" },
                new() { Name = "Dina", Age = 33, Subject = "Music" },
                new() { Name = "Karim", Age = 36, Subject = "Physical Education" },
                new() { Name = "Rana", Age = 30, Subject = "French" },
                new() { Name = "Tamer", Age = 39, Subject = "Economics" }
            };
        }
    }
}