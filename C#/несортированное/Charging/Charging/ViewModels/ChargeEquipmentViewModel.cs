using Charging.Commands;
using Charging.Models;
using System;
using System.Windows;
using System.Windows.Input;

namespace Charging.ViewModels
{
    public class ChargeEquipmentViewModel : BaseViewModel
    {
        private readonly Equipment _equipment;

        public string EquipmentName => _equipment.Name;
        public string LastChargeDate => _equipment.LastChargeDate.ToShortDateString();

        private DateTime _chargeDate = DateTime.Now;
        public DateTime ChargeDate
        {
            get => _chargeDate;
            set => SetField(ref _chargeDate, value);
        }

        private string _selectedMode = "А";
        public string SelectedMode
        {
            get => _selectedMode;
            set => SetField(ref _selectedMode, value);
        }

        public string[] Modes { get; } = { "А", "П" };

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        public ChargeEquipmentViewModel(Equipment equipment)
        {
            _equipment = equipment;
            _selectedMode = equipment.Mode ?? "А";

            SaveCommand = new RelayCommand(Save);
            CancelCommand = new RelayCommand(Cancel);
        }

        private void Save(object parameter)
        {
            _equipment.LastChargeDate = ChargeDate;
            _equipment.NextChargeDate = ChargeDate.AddDays(30); // Стандартный интервал 30 дней
            _equipment.Mode = SelectedMode;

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