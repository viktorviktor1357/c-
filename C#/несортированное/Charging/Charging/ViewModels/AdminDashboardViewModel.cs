using Charging.Commands;
using Charging.Database;
using Charging.Models;
using Charging.Services;
using Charging.Views;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace Charging.ViewModels
{
    public class AdminDashboardViewModel : BaseViewModel
    {
        private object _currentView;
        public object CurrentView
        {
            get { return _currentView; }
            set { SetField(ref _currentView, value); }
        }

        public ObservableCollection<Equipment> Equipment { get; }
        public ObservableCollection<string> Categories { get; }
        public ObservableCollection<User> Users { get; }

        public ICommand ShowEquipmentCommand { get; }
        public ICommand AddEquipmentCommand { get; }
        public ICommand ShowCategoriesCommand { get; }
        public ICommand ShowUsersCommand { get; }
        public ICommand ExportToPdfCommand { get; }
        public ICommand ExportToExcelCommand { get; }
        public ICommand SaveEquipmentCommand { get; }
        public ICommand DeleteEquipmentCommand { get; }
        public ICommand CloseCommand { get; }

        public AdminDashboardViewModel()
        {
            Equipment = new ObservableCollection<Equipment>();
            Categories = new ObservableCollection<string>();
            Users = new ObservableCollection<User>();

            ShowEquipmentCommand = new RelayCommand(param => ShowEquipment());
            AddEquipmentCommand = new RelayCommand(param => AddEquipment());
            ShowCategoriesCommand = new RelayCommand(param => ShowCategories());
            ShowUsersCommand = new RelayCommand(param => ShowUsers());
            ExportToPdfCommand = new RelayCommand(param => ExportToPdf());
            ExportToExcelCommand = new RelayCommand(param => ExportToExcel());
            SaveEquipmentCommand = new RelayCommand(SaveEquipment);
            DeleteEquipmentCommand = new RelayCommand(DeleteEquipment);
            CloseCommand = new RelayCommand(param => Application.Current.MainWindow.Close());

            LoadData();
            ShowEquipment();
        }

        private void LoadData()
        {
            using (var db = new AppDbContext())
            {
                Equipment.Clear();
                foreach (var item in db.Equipment.ToList())
                {
                    Equipment.Add(item);
                }

                Categories.Clear();
                foreach (var category in db.Equipment.Select(e => e.Category).Distinct())
                {
                    Categories.Add(category);
                }

                Users.Clear();
                foreach (var user in db.Users.ToList())
                {
                    Users.Add(user);
                }
            }
        }

        private void ShowEquipment()
        {
            CurrentView = new EquipmentView { DataContext = this };
        }

        private void ShowCategories()
        {
            CurrentView = new CategoriesView { DataContext = this };
        }

        private void ShowUsers()
        {
            CurrentView = new UsersView { DataContext = this };
        }

        private void AddEquipment()
        {
            var window = new AddEquipmentWindow
            {
                DataContext = new AddEquipmentViewModel(Categories.ToList())
            };

            if (window.ShowDialog() == true && window.DataContext is AddEquipmentViewModel vm)
            {
                using (var db = new AppDbContext())
                {
                    var newEquipment = new Equipment
                    {
                        Category = vm.SelectedCategory,
                        Name = vm.Name,
                        Model = vm.Model,
                        LastChargeDate = vm.LastChargeDate,
                        NextChargeDate = vm.NextChargeDate,
                        Mode = vm.SelectedMode
                    };

                    db.Equipment.Add(newEquipment);
                    db.SaveChanges();

                    Equipment.Add(newEquipment);
                    if (!Categories.Contains(newEquipment.Category))
                    {
                        Categories.Add(newEquipment.Category);
                    }
                }
            }
        }

        private void SaveEquipment(object parameter)
        {
            if (!(parameter is Equipment equipment)) return;

            using (var db = new AppDbContext())
            {
                db.Entry(equipment).State = EntityState.Modified;
                db.SaveChanges();
            }
        }

        private void DeleteEquipment(object parameter)
        {
            if (!(parameter is Equipment equipment)) return;

            if (MessageBox.Show("Удалить это оборудование?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            {
                return;
            }

            using (var db = new AppDbContext())
            {
                db.Equipment.Remove(equipment);
                db.SaveChanges();
                Equipment.Remove(equipment);
            }
        }

        private void ExportToPdf()
        {
            var dialog = new Microsoft.Win32.SaveFileDialog
            {
                Filter = "PDF files (*.pdf)|*.pdf",
                FileName = "Отчет по оборудованию.pdf"
            };

            if (dialog.ShowDialog() == true)
            {
                ExportService.ExportToPdf(Equipment.ToList(), dialog.FileName);
                MessageBox.Show("Экспорт в PDF завершен успешно", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void ExportToExcel()
        {
            var dialog = new Microsoft.Win32.SaveFileDialog
            {
                Filter = "Excel files (*.xlsx)|*.xlsx",
                FileName = "Отчет по оборудованию.xlsx"
            };

            if (dialog.ShowDialog() == true)
            {
                ExportService.ExportToExcel(Equipment.ToList(), dialog.FileName);
                MessageBox.Show("Экспорт в Excel завершен успешно", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}