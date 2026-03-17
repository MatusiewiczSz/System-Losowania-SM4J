using System.Collections.ObjectModel;
using StudentPicker.Models;
using StudentPicker.Services;

namespace StudentPicker.Views
{
    public partial class EditPage : ContentPage
    {
        private SchoolClass _selectedClass;
        public ObservableCollection<Student> Students { get; set; }

        public EditPage(SchoolClass selectedClass)
        {
            InitializeComponent();

            _selectedClass = selectedClass;
            Students = new ObservableCollection<Student>(_selectedClass.Students);
            StudentsList.ItemsSource = Students;
        }

        private async void OnAddClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NewStudentName.Text))
            {
                await DisplayAlert("B³¹d", "Wpisz imiê ucznia!", "OK");
                return;
            }

            if (!int.TryParse(NewStudentId.Text, out int nr))
            {
                await DisplayAlert("B³¹d", "Numer musi byæ liczb¹!", "OK");
                return;
            }

            if (Students.Any(s => s.Id == nr))
            {
                await DisplayAlert("B³¹d", $"Uczeñ z numerem {nr} ju¿ istnieje!", "OK");
                return;
            }

            var newStudent = new Student
            {
                Name = NewStudentName.Text,
                Surname = NewStudentSurname.Text ?? "",
                Id = nr,
                isPresent = true,
                wasAsked = 0
            };

            Students.Add(newStudent);

            NewStudentName.Text = string.Empty;
            NewStudentSurname.Text = string.Empty;
            NewStudentId.Text = string.Empty;
        }

        private void OnDeleteClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            if (button?.CommandParameter is Student student)
            {
                Students.Remove(student);
            }
        }

        private async void OnSaveClicked(object sender, EventArgs e)
        {
            try
            {
                _selectedClass.Students = Students.ToList();
                FileService.SaveClass(_selectedClass.FilePath, _selectedClass.Students);

                await DisplayAlert("Sukces", "Lista uczniów zosta³a zaktualizowana.", "OK");

                await Navigation.PopAsync();
            }
            catch (Exception ex)
            {
                await DisplayAlert("B³¹d zapisu", ex.Message, "OK");
            }
        }
    }
}