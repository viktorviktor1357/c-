using Charging.Commands;
using Charging.Database;
using Charging.Models;
using Charging.Services;
using Charging.Views;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace Charging.ViewModels
{
    public class UserDashboardViewModel : BaseViewModel
    {
        public ObservableCollection<Equipment> EquipmentToCharge { get; } = new ObservableCollection<Equipment>();
        public ObservableCollection<Equipment> OverdueEquipment { get; } = new ObservableCollection<Equipment>();

        public ICommand ChargeEquipmentCommand { get; }
        public ICommand ExportToPdfCommand { get; }
        public ICommand ExportToExcelCommand { get; }

        public UserDashboardViewModel()
        {
            ChargeEquipmentCommand = new RelayCommand(ChargeEquipment);
            ExportToPdfCommand = new RelayCommand(_ => ExportToPdf());
            ExportToExcelCommand = new RelayCommand(_ => ExportToExcel());

            LoadData();
        }

        private void LoadData()
        {
            using (var db = new AppDbContext())
            {
                var now = DateTime.Now;
                EquipmentToCharge.Clear();
                OverdueEquipment.Clear();

                var equipmentList = db.Equipment.ToList();
                foreach (var item in equipmentList)
                {
                    if (item.NextChargeDate <= now && !item.IsOverdue)
                    {
                        EquipmentToCharge.Add(item);
                    }
                    else if (item.IsOverdue)
                    {
                        OverdueEquipment.Add(item);
                    }
                }
            }
        }

        private void ChargeEquipment(object parameter)
        {
            if (!(parameter is Equipment equipment)) return;

            var window = new ChargeEquipmentWindow
            {
                DataContext = new ChargeEquipmentViewModel(equipment)
            };

            if (window.ShowDialog() == true)
            {
                using (var db = new AppDbContext())
                {
                    db.Entry(equipment).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
                    db.SaveChanges();
                    LoadData();
                }
            }
        }

        private void ExportToPdf()
        {
            var dialog = new Microsoft.Win32.SaveFileDialog
            {
                Filter = "PDF files (*.pdf)|*.pdf",
                FileName = "Мое оборудование.pdf"
            };

            if (dialog.ShowDialog() == true)
            {
                var allEquipment = EquipmentToCharge.Concat(OverdueEquipment).ToList();
                ExportService.ExportToPdf(allEquipment, dialog.FileName);
                MessageBox.Show("Экспорт в PDF завершен успешно", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void ExportToExcel()
        {
            var dialog = new Microsoft.Win32.SaveFileDialog
            {
                Filter = "Excel files (*.xlsx)|*.xlsx",
                FileName = "Мое оборудование.xlsx"
            };

            if (dialog.ShowDialog() == true)
            {
                var allEquipment = EquipmentToCharge.Concat(OverdueEquipment).ToList();
                ExportService.ExportToExcel(allEquipment, dialog.FileName);
                MessageBox.Show("Экспорт в Excel завершен успешно", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}