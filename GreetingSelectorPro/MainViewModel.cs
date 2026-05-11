using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace GreetingSelectorPro
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private string _userName;
        private string _selectedLanguage;
        private string _outputText;

        public string UserName
        {
            get => _userName;
            set
            {
                _userName = value;
                OnPropertyChanged();
                CommandManager.InvalidateRequerySuggested();
            }
        }

        public string SelectedLanguage
        {
            get => _selectedLanguage;
            set
            {
                _selectedLanguage = value;
                OnPropertyChanged();
                UpdateCommandLogic();
            }
        }

        public string OutputText
        {
            get => _outputText;
            set { _outputText = value; OnPropertyChanged(); }
        }

        public string Country { get; } = "Россия";

        public ObservableCollection<string> Languages { get; } = new ObservableCollection<string>();

        public RelayCommand GreetCommand { get; }

        private readonly Dictionary<string, Func<string, string>> _greetings;

        public MainViewModel()
        {
            Languages.Add("Русский");
            Languages.Add("English");
            Languages.Add("Deutsch");
            Languages.Add("Испанский");
            Languages.Add("Башкирский");

            _greetings = new Dictionary<string, Func<string, string>>
            {
                { "Русский",    name => $"Привет, {name}!" },
                { "English",    name => $"Hello, {name}!" },
                { "Deutsch",    name => $"Hallo, {name}!" },
                { "Испанский",  name => $"¡Hola, {name}!" },
                { "Башкирский", name => $"Сәләм, {name}!" }
            };

            GreetCommand = new RelayCommand(_ => { }, CanExecuteGreet);

            SelectedLanguage = "Русский";
        }

        public void UpdateCommandLogic()
        {
            if (!string.IsNullOrEmpty(SelectedLanguage) &&
                _greetings.TryGetValue(SelectedLanguage, out var greetFunc))
            {
                GreetCommand.SetAction(_ =>
                {
                    OutputText = greetFunc(UserName ?? "Гость");
                });
            }
        }

        private bool CanExecuteGreet(object parameter) => !string.IsNullOrWhiteSpace(UserName);

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}