namespace TeachersApp
{
    class Program : ProgramBase
    {
        static void Main(string[] args)
        {
            string path = @"D:\vs stuff\stuff\Teachers\teachers.json";

            List<Teacher> teachers;

            if (File.Exists(path))
            {
                string Existingfile = File.ReadAllText(path);
                teachers = JsonSerializer.Deserialize<List<Teacher>>(Existingfile) ?? new List<Teacher>();
            }
            else
            {
                 teachers = new List<Teacher>();
            }

            teachers.AddRange(Techers());

            string json = JsonSerializer.Serialize(teachers, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(path, json);

            Console.WriteLine($"Teachers saved to: {path}");
        }
    }
}
