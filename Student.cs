using System;
using System.IO;
using System.Text;

namespace Week4_4._2
{
    internal class Student
    {
        public int id { get; set; }
        public string Name { get; set; } = string.Empty;
        public float GPA { get; set; }

        
        public void SaveToTextFile(string fullPath)
        {
            if (string.IsNullOrWhiteSpace(fullPath))
                throw new ArgumentException("fullPath must not be null or whitespace.", nameof(fullPath));

            var dir = Path.GetDirectoryName(fullPath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                Directory.CreateDirectory(dir);

            
            using var writer = new StreamWriter(fullPath, false, Encoding.UTF8);
            writer.WriteLine($"Exported: {DateTime.Now:O}");
            writer.WriteLine($"ID: {id}");
            writer.WriteLine($"Name: {Name}");
            writer.WriteLine($"GPA: {GPA:F2}");
        }
    }
}
