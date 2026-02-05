using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Week4_4._2
{
    internal static class Program
    {
        // Shared students list accessible from forms
        public static List<Student> Students { get; } = new List<Student>
        {
            new Student { Name = "Sam", id = 1, GPA = 3.7f },
            new Student { Name = "Bob", id = 2, GPA = 3.4f },
            new Student { Name = "Carlos", id = 3, GPA = 2.9f }
        };

        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
    }
}
