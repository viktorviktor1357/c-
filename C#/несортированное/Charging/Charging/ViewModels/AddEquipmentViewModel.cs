using Charging.Commands;
using Charging.Models;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Input;

namespace Charging.ViewModels
{
    public class AddEquipmentViewModel : BaseViewModel
    {
        private string _selectedCategory;
        public string SelectedCategory
        {
            get => _selectedCategory;
            set => SetField(ref _selectedCategory, value);
        }

        private string _name;
        public string Name
        {
            get => _name;
            set => SetField(ref _name, value);
        }

        private string _model;
        public string Model
        {
            get => _model;
            set => SetField(ref _model, value);
        }

        private DateTime _lastChargeDate = DateTime.Now;
        public DateTime LastChargeDate
        {
            get => _lastChargeDate;
            set => SetField(ref _lastChargeDate, value);
        }

        private DateTime _nextChargeDate = DateTime.Now.AddDays(30);
        public DateTime NextChargeDate
        {
            get => _nextChargeDate;
            set => SetField(ref _nextChargeDate, value);
        }

        private string _selectedMode = "А";
        public string SelectedMode
        {
            get => _selectedMode;
            set => SetField(ref _selectedMode, value);
        }

        public List<string> Categories { get; }
        public List<string> Modes { get; } = new List<string> { "А", "П" };

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        public AddEquipmentViewModel(List<string> categories)
        {
            Categories = categories;
            SaveCommand = new RelayCommand(Save);
            CancelCommand = new RelayCommand(Cancel);
        }

        private void Save(object parameter)
        {
            if (string.IsNullOrWhiteSpace(SelectedCategory) || string.IsNullOrWhiteSpace(Name))
            {
                MessageBox.Show("Заполните обязательные поля (Категория и Наименование)");
                return;
            }

            if (NextChargeDate <= LastChargeDate)
            {
                MessageBox.Show("Дата следующей зарядки должна быть позже последней зарядки");
                return;
            }

            if (parameter is Window window)
            {
                window.DialogResult = true;
                window.Close();
            }
        }

        private void Cancel(object parameter)
        {
            if (parameter is Window window)
            {
                window.DialogResult = false;
                window.Close();
            }
        }
    }
}