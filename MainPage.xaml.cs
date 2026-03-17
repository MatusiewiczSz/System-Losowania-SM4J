using StudentPicker.Models;
using StudentPicker.Services;
using StudentPicker.Views;

namespace StudentPicker
{
    public partial class MainPage : ContentPage
    {
        SchoolClass currentClass;
        int luckyNumber = new Random().Next(1, 35);

        public MainPage()
        {
            InitializeComponent();
            LuckyNumberLabel.Text = $"Szczęśliwy numerek dziś: {luckyNumber}";
        }

        private async void OnClassSelected(object sender, EventArgs e)
        {
            var picker = (Picker)sender;
            int selectedIndex = picker.SelectedIndex;

            if (selectedIndex != -1)
            {
                var paths = FileService.GetSavedFiles();
                var path = paths[selectedIndex];

                currentClass = new SchoolClass(path, FileService.LoadStudents(path));

                await DisplayAlert("Klasa zmieniona", $"Wczytano: {currentClass.Name}", "OK");
            }
        }

        private async void OnAddNewClassClicked(object sender, EventArgs e)
        {
            string className = await DisplayPromptAsync("Nowa klasa", "Wprowadź nazwę klasy:", "OK", "Anuluj");
            if (string.IsNullOrWhiteSpace(className)) return;

            try
            {
                string fileName = $"{className.Trim()}.txt";
                string localPath = Path.Combine(FileSystem.AppDataDirectory, fileName);

                if (File.Exists(localPath))
                {
                    await DisplayAlert("Błąd", "Klasa o tej nazwie już istnieje!", "OK");
                    return;
                }

                File.WriteAllText(localPath, string.Empty);
                FileService.SaveFilePathToList(localPath);
                currentClass = new SchoolClass(localPath, new List<Student>());
                RefreshClassList(); await Navigation.PushAsync(new EditPage(currentClass));
            }
            catch (Exception ex)
            {
                await DisplayAlert("Błąd", $"Nie udało się utworzyć klasy: {ex.Message}", "OK");
            }
        }

        private async void OnLoadClicked(object sender, EventArgs e)
        {
            try
            {
                var customFileType = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
                {
                    { DevicePlatform.iOS, new[] { "public.plain-text" } },
                    { DevicePlatform.Android, new[] { "text/plain" } },
                    { DevicePlatform.WinUI, new[] { ".txt" } },
                    { DevicePlatform.macOS, new[] { "public.plain-text" } },
                });

                var result = await FilePicker.Default.PickAsync(new PickOptions
                {
                    PickerTitle = "Wybierz plik klasy (.txt)",
                    FileTypes = customFileType
                });

                if (result != null)
                {
                    FileService.SaveFilePathToList(result.FullPath);
                    currentClass = new SchoolClass(result.FullPath, FileService.LoadStudents(result.FullPath));

                    RefreshClassList();
                    await DisplayAlert("Sukces", $"Wczytano {currentClass.Students.Count} uczniów.", "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Błąd", "Nie udało się otworzyć pliku: " + ex.Message, "OK");
            }
        }

        private void RefreshClassList()
        {
            var files = FileService.GetSavedFiles().ToList();
            ClassPicker.ItemsSource = files.Select(p => Path.GetFileName(p)).ToList();

            if (currentClass != null)
            {
                int index = files.IndexOf(currentClass.FilePath);
                if (index != -1) ClassPicker.SelectedIndex = index;
            }
        }

        private async void OnDeleteClassClicked(object sender, EventArgs e)
        {
            if (ClassPicker.SelectedIndex == -1)
            {
                await DisplayAlert("Błąd", "Najpierw wybierz klasę z listy.", "OK");
                return;
            }

            var paths = FileService.GetSavedFiles();
            string pathToRemove = paths[ClassPicker.SelectedIndex];

            if (await DisplayAlert("Potwierdzenie", $"Czy usunąć klasę z listy?", "Tak", "Nie"))
            {
                FileService.RemoveFilePathFromList(pathToRemove);
                if (currentClass?.FilePath == pathToRemove)
                {
                    currentClass = null;
                    ResultLabel.Text = "Kogo wylosować?";
                }
                RefreshClassList();
            }
        }

        public async void OnDrawClicked(object sender, EventArgs e)
        {
            if (currentClass == null || currentClass.Students.Count == 0)
            {
                await DisplayAlert("Błąd", "Najpierw wczytaj listę uczniów", "OK");
                return;
            }

            var students = currentClass.Students;
            List<Student> presentStudents = students.Where(s => s.isPresent && s.wasAsked == 0 && s.Id != luckyNumber).ToList();

            if (presentStudents.Count < 1)
            {
                foreach (var s in students) s.wasAsked = 0;
                presentStudents = students.Where(s => s.isPresent && s.Id != luckyNumber).ToList();
            }

            Random rnd = new Random();

            for (int i = 0; i < 15; i++)
            {
                var randomStudent = students[rnd.Next(students.Count)];
                ResultLabel.Text = randomStudent.Name;
                ResultLabel.TextColor = Colors.Gray;
                await ResultLabel.ScaleTo(1.1, 50);
                await ResultLabel.ScaleTo(1.0, 50);
            }

            var pickedStudent = presentStudents[rnd.Next(presentStudents.Count)];

            if (pickedStudent != null)
            {
                foreach (var s in students) if (s.wasAsked > 0) s.wasAsked--;

                pickedStudent.wasAsked = 3;
                ResultLabel.Text = pickedStudent.Name;
                ResultLabel.TextColor = Colors.White;

                FileService.SaveClass(currentClass.FilePath, students);
            }
        }

        private async void OnEditClicked(object sender, EventArgs e)
        {
            if (currentClass == null)
            {
                await DisplayAlert("Błąd", "Najpierw wczytaj plik!", "OK");
                return;
            }

            await Navigation.PushAsync(new EditPage(currentClass));
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            RefreshClassList();
        }
    }
}