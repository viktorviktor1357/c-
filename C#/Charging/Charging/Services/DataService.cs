// Services/DataService.cs
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Charging.Model;
using Newtonsoft.Json;

public class DataService
{
    private const string UsersFile = "users.json";
    private const string CategoriesFile = "categories.json";
    private const string EquipmentFile = "equipment.json";
    private const string ChargeRecordsFile = "chargerecords.json";

    private List<User> _users;
    private List<Category> _categories;
    private List<Equipment> _equipment;
    private List<ChargeRecord> _chargeRecords;

    public DataService()
    {
        LoadData();

        // Initialize with admin user if none exists
        if (!_users.Any(u => u.Role == "Admin"))
        {
            _users.Add(new User
            {
                Id = 1,
                Username = "admin",
                Password = "admin123",
                Role = "Admin"
            });
            SaveUsers();

            _users.Add(new User
            {
                Id = 1,
                Username = "user",
                Password = "user123",
                Role = "User"
            });
            SaveUsers();
        }
    }

    #region Users
    public List<User> GetUsers() => _users;
    public User GetUser(int id) => _users.FirstOrDefault(u => u.Id == id);
    public User Authenticate(string username, string password) =>
        _users.FirstOrDefault(u => u.Username == username && u.Password == password);

    public void AddUser(User user)
    {
        user.Id = _users.Any() ? _users.Max(u => u.Id) + 1 : 1;
        _users.Add(user);
        SaveUsers();
    }

    private void SaveUsers() => File.WriteAllText(UsersFile, JsonConvert.SerializeObject(_users));
    #endregion

    #region Categories
    public List<Category> GetCategories() => _categories;
    public Category GetCategory(int id) => _categories.FirstOrDefault(c => c.Id == id);

    public void AddCategory(Category category)
    {
        category.Id = _categories.Any() ? _categories.Max(c => c.Id) + 1 : 1;
        _categories.Add(category);
        SaveCategories();
    }

    private void SaveCategories() => File.WriteAllText(CategoriesFile, JsonConvert.SerializeObject(_categories));
    #endregion

    #region Equipment
    public List<Equipment> GetEquipment() => _equipment;
    public Equipment GetEquipment(int id) => _equipment.FirstOrDefault(e => e.Id == id);
    public List<Equipment> GetEquipmentByCategory(int categoryId) =>
        _equipment.Where(e => e.CategoryId == categoryId).ToList();

    public void AddEquipment(Equipment equipment)
    {
        equipment.Id = _equipment.Any() ? _equipment.Max(e => e.Id) + 1 : 1;
        equipment.LastCharged = DateTime.Now;
        _equipment.Add(equipment);
        SaveEquipment();
    }

    private void SaveEquipment() => File.WriteAllText(EquipmentFile, JsonConvert.SerializeObject(_equipment));
    #endregion

    #region ChargeRecords
    public List<ChargeRecord> GetChargeRecords() => _chargeRecords;
    public List<ChargeRecord> GetChargeRecordsByUser(int userId) =>
        _chargeRecords.Where(c => c.UserId == userId).ToList();

    public void AddChargeRecord(ChargeRecord record)
    {
        record.Id = _chargeRecords.Any() ? _chargeRecords.Max(c => c.Id) + 1 : 1;
        record.ChargeDate = DateTime.Now;
        _chargeRecords.Add(record);

        // Update equipment's last charged date
        var equipment = _equipment.FirstOrDefault(e => e.Id == record.EquipmentId);
        if (equipment != null)
        {
            equipment.LastCharged = DateTime.Now;
            SaveEquipment();
        }

        SaveChargeRecords();
    }

    private void SaveChargeRecords() => File.WriteAllText(ChargeRecordsFile, JsonConvert.SerializeObject(_chargeRecords));
    #endregion

    #region Helper Methods
    public List<Equipment> GetEquipmentNeedingCharge()
    {
        var now = DateTime.Now;
        return _equipment.Where(e =>
            (now - e.LastCharged).TotalHours > e.PassiveModeHours ||
            (now - e.LastCharged).TotalHours > e.ActiveModeHours
        ).ToList();
    }

    public List<Equipment> GetOverdueEquipment()
    {
        var now = DateTime.Now;
        return _equipment.Where(e =>
            (now - e.LastCharged).TotalHours > e.PassiveModeHours * 1.5 ||
            (now - e.LastCharged).TotalHours > e.ActiveModeHours * 1.5
        ).ToList();
    }
    #endregion

    #region Data Loading
    private void LoadData()
    {
        _users = File.Exists(UsersFile) ?
            JsonConvert.DeserializeObject<List<User>>(File.ReadAllText(UsersFile)) :
            new List<User>();

        _categories = File.Exists(CategoriesFile) ?
            JsonConvert.DeserializeObject<List<Category>>(File.ReadAllText(CategoriesFile)) :
            new List<Category>();

        _equipment = File.Exists(EquipmentFile) ?
            JsonConvert.DeserializeObject<List<Equipment>>(File.ReadAllText(EquipmentFile)) :
            new List<Equipment>();

        _chargeRecords = File.Exists(ChargeRecordsFile) ?
            JsonConvert.DeserializeObject<List<ChargeRecord>>(File.ReadAllText(ChargeRecordsFile)) :
            new List<ChargeRecord>();
    }
    #endregion
}