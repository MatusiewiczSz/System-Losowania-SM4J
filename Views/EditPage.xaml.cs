using System.Collections.ObjectModel;
using StudentPicker.Models;
using StudentPicker.Services;

namespace StudentPicker.Views
{
    public partial class EditPage : ContentPage
    {
        string _filePath;
        public ObservableCollection<Student> Students { get; set; }

        public EditPage(string filePath, List<Student> loadedStudents)
        {
            InitializeComponent();
            _filePath = filePath;

            Students = new ObservableCollection<Student>(loadedStudents);
            StudentsList.ItemsSource = Students;
        }

        private async void OnAddClicked(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(NewStudentName.Text))
            {
                if (!int.TryParse(NewStudentId.Text, out int nr))
                {
                    await DisplayAlert("B³¹d", "Numer musi byæ liczb¹!", "OK");
                    return;
                }

                if (Students.Any(s => s.Id == nr))
                {
                    await DisplayAlert("B³¹d", $"Uczeñ z numerem {nr} ju¿ istnieje na liœcie!", "OK");
                    return;
                }

                var newStudent = new Student
                {
                    Name = NewStudentName.Text,
                    Surname = NewStudentSurname.Text,
                    Id = nr,
                    isPresent = true,
                    wasAsked = 0
                };

                Students.Add(newStudent);
                NewStudentName.Text = "";
                NewStudentSurname.Text = "";
                NewStudentId.Text = "";
            }
        }

        private void OnDeleteClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            var student = button?.CommandParameter as Student;
            if (student != null)
            {
                Students.Remove(student);
            }
        }

        private async void OnSaveClicked(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(NewStudentName.Text))
            {
                if (!int.TryParse(NewStudentId.Text, out int nr))
                {
                    await DisplayAlert("B³¹d", "Numer musi byæ liczb¹!", "OK");
                    return;
                }

                if (Students.Any(s => s.Id == nr))
                {
                    await DisplayAlert("B³¹d", $"Uczeñ z numerem {nr} ju¿ istnieje na liœcie!", "OK");
                    return;
                }

                try
                {
                    FileService.SaveClass(_filePath, Students.ToList());

                    await DisplayAlert("Sukces", "Plik zosta³ zaktualizowany", "OK");
                    await Navigation.PopAsync();
                }
                catch (Exception ex)
                {
                    await DisplayAlert("B³¹d zapisu", ex.Message, "OK");
                }
            }
        }
    }
}