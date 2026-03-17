using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StudentPicker.Models;

namespace StudentPicker.Services
{
    public static class FileService
    {
        private const string SavedFilesKey = "saved_classes_paths";

        public static void SaveFilePathToList(string path)
        {
            var currentPaths = GetSavedFiles().ToList();
            if (!currentPaths.Contains(path))
            {
                currentPaths.Add(path);
                Preferences.Set(SavedFilesKey, string.Join("|", currentPaths));
            }
        }

        public static string[] GetSavedFiles()
        {
            var saved = Preferences.Get(SavedFilesKey, string.Empty);
            return string.IsNullOrEmpty(saved) ? Array.Empty<string>() : saved.Split('|');
        }

        private static string FilePath(string FilePath) => Path.Combine(FileSystem.AppDataDirectory, $"{FilePath}");

        public static void SaveClass(string className, List<Student> students)
        {
            var Lines = students.Select(s=>s.ToString()).ToList();
            File.WriteAllLines(FilePath(className), Lines);
        }

        public static List<Student> LoadStudents(string className)
        {
            string Path = FilePath(className);

            var students = new List<Student>();
            var Lines = File.ReadAllLines(Path);

            foreach (var line in Lines)
            {
                var parts = line.Split("; ");
                students.Add(new Student { Name = parts[0], Surname = parts[1], Id = int.Parse(parts[2]), isPresent = bool.Parse(parts[3]), wasAsked = int.Parse(parts[4]) }); 
            }

            return students;
        }

        public static void RemoveFilePathFromList(string pathToRemove)
        {
            var currentPaths = GetSavedFiles().ToList();
            if (currentPaths.Contains(pathToRemove))
            {
                currentPaths.Remove(pathToRemove);
                Preferences.Set(SavedFilesKey, string.Join("|", currentPaths));
            }
        }
    }
}
