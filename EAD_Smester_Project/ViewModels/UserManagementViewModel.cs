using EAD_Smester_Project.Core;
using EAD_Smester_Project.Models;
using EAD_Smester_Project.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace EAD_Smester_Project.ViewModels;

public sealed class UserManagementViewModel : ObservableObject
{
    private readonly IUserService _userService;
    private readonly Action _backAction;

    private User? _selectedUser;
    private string _username = string.Empty;
    private string _password = string.Empty;
    private int _selectedRoleId;
    private bool _isActive = true;
    private string _statusMessage = string.Empty;

    public UserManagementViewModel(IUserService userService, Action backAction)
    {
        _userService = userService;
        _backAction = backAction;

        Users = new ObservableCollection<User>();
        Roles = new ObservableCollection<Role>();

        BackCommand = new RelayCommand(Back);
        SaveCommand = new RelayCommand(Save);
        DeleteCommand = new RelayCommand(Delete, () => SelectedUser is not null);
        NewCommand = new RelayCommand(ClearForm);

        LoadData();
    }

    public ObservableCollection<User> Users { get; }
    public ObservableCollection<Role> Roles { get; }

    public User? SelectedUser
    {
        get => _selectedUser;
        set
        {
            if (SetProperty(ref _selectedUser, value))
            {
                if (value is not null)
                {
                    Username = value.Username;
                    SelectedRoleId = value.RoleId;
                    IsActive = value.IsActive;
                    Password = string.Empty;
                }

                (DeleteCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
        }
    }

    public string Username
    {
        get => _username;
        set => SetProperty(ref _username, value);
    }

    public string Password
    {
        get => _password;
        set => SetProperty(ref _password, value);
    }

    public int SelectedRoleId
    {
        get => _selectedRoleId;
        set => SetProperty(ref _selectedRoleId, value);
    }

    public bool IsActive
    {
        get => _isActive;
        set => SetProperty(ref _isActive, value);
    }

    public string StatusMessage
    {
        get => _statusMessage;
        private set => SetProperty(ref _statusMessage, value);
    }

    public ICommand BackCommand { get; }
    public ICommand SaveCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand NewCommand { get; }

    public bool TrySavePendingChanges()
    {
        if (SelectedUser is null)
        {
            return true;
        }

        return SaveCore();
    }

    private void LoadData()
    {
        Users.Clear();
        foreach (var user in _userService.GetAllUsers())
        {
            Users.Add(user);
        }

        Roles.Clear();
        foreach (var role in _userService.GetAllRoles())
        {
            Roles.Add(role);
        }

        if (SelectedRoleId == 0 && Roles.Count > 0)
        {
            SelectedRoleId = Roles[0].Id;
        }
    }

    private void Save()
    {
        SaveCore();
    }

    private bool SaveCore()
    {
        if (string.IsNullOrWhiteSpace(Username))
        {
            StatusMessage = "Username is required.";
            return false;
        }

        if (Username.Trim().Length < 3)
        {
            StatusMessage = "Username must be at least 3 characters long.";
            return false;
        }

        if (Roles.All(role => role.Id != SelectedRoleId))
        {
            StatusMessage = "Please select a valid role.";
            return false;
        }

        if (SelectedUser is null && string.IsNullOrWhiteSpace(Password))
        {
            StatusMessage = "Password is required for new users.";
            return false;
        }

        if (!string.IsNullOrWhiteSpace(Password) && Password.Trim().Length < 6)
        {
            StatusMessage = "Password must be at least 6 characters long.";
            return false;
        }

        try
        {
            if (SelectedUser is null)
            {
                var newUser = _userService.AddUser(Username, Password, SelectedRoleId);
                Users.Add(newUser);
                SelectedUser = newUser;
                Password = string.Empty;
                StatusMessage = "User created successfully.";
                return true;
            }

            var updated = _userService.UpdateUser(SelectedUser.Id, Username, SelectedRoleId, IsActive, string.IsNullOrWhiteSpace(Password) ? null : Password);
            SelectedUser.Username = updated.Username;
            SelectedUser.RoleId = updated.RoleId;
            SelectedUser.IsActive = updated.IsActive;
            if (updated.Role is not null)
            {
                SelectedUser.Role = updated.Role;
            }

            OnPropertyChanged(nameof(Users));
            Password = string.Empty;
            StatusMessage = "User updated successfully.";
            return true;
        }
        catch (Exception ex)
        {
            StatusMessage = ex.Message;
            return false;
        }
    }

    private void Delete()
    {
        if (SelectedUser is null)
        {
            return;
        }

        try
        {
            _userService.DeleteUser(SelectedUser.Id);
            Users.Remove(SelectedUser);
            ClearForm();
            StatusMessage = "User deleted successfully.";
        }
        catch (Exception ex)
        {
            StatusMessage = ex.Message;
        }
    }

    private void ClearForm()
    {
        SelectedUser = null;
        Username = string.Empty;
        Password = string.Empty;
        IsActive = true;
        StatusMessage = string.Empty;

        if (Roles.Count > 0)
        {
            SelectedRoleId = Roles[0].Id;
        }
    }

    private void Back()
    {
        if (!TrySavePendingChanges())
        {
            return;
        }

        _backAction();
    }
}
