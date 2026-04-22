using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using DateApp.Models;

namespace DateApp.ViewModels
{
    public class ViewModelBase : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string name = null!) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string name = null!)
        {
            if (Equals(field, value)) return false;
            field = value;
            OnPropertyChanged(name);
            return true;
        }
    }

    public class MainViewModel : ViewModelBase
    {
        private Date? _currentDate;
        private string? _statusMessage;
        private bool _isError;

        public int InputDay { get; set; } = 25;
        public int InputMonth { get; set; } = 3;
        public int InputYear { get; set; } = 1980;

        public string DisplayDate => _currentDate?.ToString() ?? "Дата не установлена";
        public string? StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }
        public bool IsError
        {
            get => _isError;
            set => SetProperty(ref _isError, value);
        }

        public ICommand InitializeCommand { get; }
        public ICommand AddDaysCommand { get; }
        public ICommand AddMonthsCommand { get; }
        public ICommand AddYearsCommand { get; }

        public MainViewModel()
        {
            InitializeCommand = new RelayCommand(InitializeDate);
            AddDaysCommand = new RelayCommand(() => PerformOperation(d => d.AddDays(10)));
            AddMonthsCommand = new RelayCommand(() => PerformOperation(d => d.AddMonths(1)));
            AddYearsCommand = new RelayCommand(() => PerformOperation(d => d.AddYears(1)));
            InitializeDate();
        }

        private void InitializeDate()
        {
            try
            {
                _currentDate = new Date(InputDay, InputMonth, InputYear);
                StatusMessage = "Дата создана.";
                IsError = false;
                OnPropertyChanged(nameof(DisplayDate));
            }
            catch (ArgumentException ex)
            {
                StatusMessage = $"Ошибка: {ex.Message}";
                IsError = true;
            }
        }

        private void PerformOperation(Action<Date> op)
        {
            if (_currentDate == null)
            {
                StatusMessage = "Сначала создайте дату.";
                IsError = true;
                return;
            }
            try
            {
                op(_currentDate);
                StatusMessage = "Операция выполнена.";
                IsError = false;
                OnPropertyChanged(nameof(DisplayDate));
            }
            catch (Exception ex)
            {
                StatusMessage = $"Ошибка: {ex.Message}";
                IsError = true;
            }
        }
    }
}