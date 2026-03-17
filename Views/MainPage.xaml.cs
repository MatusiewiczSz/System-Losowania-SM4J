using StudentPicker.Models;
using StudentPicker.Services;
using System.Collections.ObjectModel;
using StudentPicker.Views;

namespace StudentPicker
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        List<Student> currentStudents = new List<Student>();
        int luckyNumber = new Random().Next(1, 35);
        string currentFilePath = string.Empty;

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
                currentFilePath = paths[selectedIndex];
                currentStudents = FileService.LoadStudents(currentFilePath);

                await DisplayAlert("Klasa zmieniona", $"Wczytano: {Path.GetFileName(currentFilePath)}", "OK");
            }
        }

        private async void OnLoadClicked(object sender, EventArgs e)
        {
            try
            {
                var customFileType = new FilePickerFileType(
                    new Dictionary<DevicePlatform, IEnumerable<string>>
                    {
                { DevicePlatform.iOS, new[] { "public.plain-text" } },
                { DevicePlatform.Android, new[] { "text/plain" } },
                { DevicePlatform.WinUI, new[] { ".txt" } },
                { DevicePlatform.Tizen, new[] { "*/*" } },
                { DevicePlatform.macOS, new[] { "public.plain-text" } },
                    });

                var options = new PickOptions
                {
                    PickerTitle = "Wybierz plik klasy (.txt)",
                    FileTypes = customFileType
                };

                var result = await FilePicker.Default.PickAsync(options);

                if (result != null)
                {
                    currentFilePath = result.FullPath;

                    FileService.SaveFilePathToList(currentFilePath);
                    currentStudents = FileService.LoadStudents(currentFilePath);
                    RefreshClassList();

                    await DisplayAlert("Sukces", $"Wczytano {currentStudents.Count} uczniów.", "OK");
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
            if (!string.IsNullOrEmpty(currentFilePath))
            {
                int index = files.IndexOf(currentFilePath);

                if (index != -1)
                {
                    ClassPicker.SelectedIndex = index;
                }
            }
        }


        private async void OnDeleteClassClicked(object sender, EventArgs e)
        {
            if (ClassPicker.SelectedIndex == -1)
            {
                await DisplayAlert("Błąd", "Najpierw wybierz klasę z listy, którą chcesz usunąć.", "OK");
                return;
            }

            var paths = FileService.GetSavedFiles();
            string pathToRemove = paths[ClassPicker.SelectedIndex];
            string fileName = Path.GetFileName(pathToRemove);

            bool confirm = await DisplayAlert("Potwierdzenie", $"Czy na pewno chcesz usunąć klasę '{fileName}' z listy zapamiętanych?", "Tak", "Nie");

            if (confirm)
            {
                FileService.RemoveFilePathFromList(pathToRemove);
                if (currentFilePath == pathToRemove)
                {
                    currentFilePath = string.Empty;
                    currentStudents = new List<Student>();
                    ResultLabel.Text = "Kogo wylosować?";
                }
                RefreshClassList();

                await DisplayAlert("Sukces", "Klasa została usunięta z listy.", "OK");
            }
        }


        public async void OnDrawClicked(object sender, EventArgs e)
        {
            if (currentStudents == null || currentStudents.Count == 0)
            {
                await DisplayAlert("Błąd", "Najpierw wczytaj listę uczniów", "OK");
                return;
            }

            List<Student> presentStudents = currentStudents.Where(s => s.isPresent && s.wasAsked == 0 && s.Id != luckyNumber).ToList();

            if (presentStudents.Count < 1)
            {
                foreach (var s in currentStudents) s.wasAsked = 0;
                presentStudents = currentStudents.Where(s => s.isPresent && s.Id != luckyNumber).ToList();
            }

            Random rnd = new Random();

            var allIds = currentStudents.Select(s => s.Id).ToList();
            for (int i = 0; i < 15; i++)
            {
                int randomId = allIds[rnd.Next(allIds.Count)];
                var studentToShow = currentStudents.FirstOrDefault(s => s.Id == randomId);

                ResultLabel.Text = studentToShow?.Name ?? "...";
                ResultLabel.TextColor = Colors.Gray;
                await ResultLabel.ScaleTo(1.1, 50);
                await ResultLabel.ScaleTo(1.0, 50);
            }

            var availableIds = presentStudents.Select(s => s.Id).ToList();
            int winnerId = availableIds[rnd.Next(availableIds.Count)];

            var pickedStudent = presentStudents.FirstOrDefault(s => s.Id == winnerId);

            if (pickedStudent != null)
            {
                foreach (Student student1 in currentStudents)
                {
                    if (student1.wasAsked > 0)
                    {
                        student1.wasAsked -= 1;
                    }
                }

                pickedStudent.wasAsked = 3;
                ResultLabel.Text = pickedStudent.Name;
                ResultLabel.TextColor = Colors.White;

                FileService.SaveClass(currentFilePath, currentStudents);
            }
        }

        private async void OnEditClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentFilePath))
            {
                await DisplayAlert("Błąd", "Najpierw wczytaj plik!", "OK");
                return;
            }
            await Navigation.PushAsync(new EditPage(currentFilePath, currentStudents));
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            RefreshClassList();
        }
    }

}
