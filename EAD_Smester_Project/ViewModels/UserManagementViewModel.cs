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
    private bool _isStatusError = false;
    private string _backendErrorMessage = string.Empty;

    public UserManagementViewModel(IUserService userService, Action backAction)
    {
        _userService = userService;
        _backAction = backAction;

        Users = new ObservableCollection<User>();
        Roles = new ObservableCollection<Role>();

        BackCommand = new RelayCommand(Back);
        SaveCommand = new RelayCommand(Save);
        DeleteCommand = new RelayCommand(Delete, () => SelectedUser is not null);
        NewCommand = new RelayCommand(() => ClearForm());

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

                OnPropertyChanged(nameof(SaveButtonText));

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

    public bool IsStatusError
    {
        get => _isStatusError;
        private set => SetProperty(ref _isStatusError, value);
    }

    public string BackendErrorMessage
    {
        get => _backendErrorMessage;
        private set
        {
            if (SetProperty(ref _backendErrorMessage, value))
            {
                OnPropertyChanged(nameof(HasBackendError));
            }
        }
    }

    public bool HasBackendError => !string.IsNullOrWhiteSpace(BackendErrorMessage);

    public ICommand BackCommand { get; }
    public ICommand SaveCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand NewCommand { get; }

    public string SaveButtonText => SelectedUser is null ? "Add User" : "Update User";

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
        ClearBackendError();

        if (string.IsNullOrWhiteSpace(Username))
        {
            StatusMessage = "Username is required.";
            IsStatusError = true;
            return false;
        }

        if (Username.Trim().Length < 3)
        {
            StatusMessage = "Username must be at least 3 characters long.";
            IsStatusError = true;
            return false;
        }

        if (Roles.All(role => role.Id != SelectedRoleId))
        {
            StatusMessage = "Please select a valid role.";
            IsStatusError = true;
            return false;
        }

        if (SelectedUser is null && string.IsNullOrWhiteSpace(Password))
        {
            StatusMessage = "Password is required for new users.";
            IsStatusError = true;
            return false;
        }

        if (!string.IsNullOrWhiteSpace(Password) && Password.Trim().Length < 6)
        {
            StatusMessage = "Password must be at least 6 characters long.";
            IsStatusError = true;
            return false;
        }

        // Check for duplicate username
        if (_userService.UsernameExists(Username.Trim(), SelectedUser?.Id))
        {
            StatusMessage = "Username already exists. Please choose a different username.";
            IsStatusError = true;
            return false;
        }

        try
        {
            if (SelectedUser is null)
            {
                // New user
                _userService.AddUser(Username, Password, SelectedRoleId);
                // Reload users from database
                LoadData();
                ClearForm(clearStatus: true);
                StatusMessage = "User created successfully.";
                IsStatusError = false;
                return true;
            }
            else
            {
                // Update existing user
                _userService.UpdateUser(SelectedUser.Id, Username, SelectedRoleId, IsActive, string.IsNullOrWhiteSpace(Password) ? null : Password);
                // Reload users from database to refresh the grid
                LoadData();
                ClearForm(clearStatus: true);
                StatusMessage = "User updated successfully.";
                IsStatusError = false;
                return true;
            }
        }
        catch (Exception ex)
        {
            SetBackendError(ex.Message);
            StatusMessage = ex.Message;
            IsStatusError = true;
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
            IsStatusError = false;
        }
        catch (Exception ex)
        {
            SetBackendError(ex.Message);
            StatusMessage = ex.Message;
            IsStatusError = true;
        }
    }

    private void ClearForm(bool clearStatus = true)
    {
        SelectedUser = null;
        Username = string.Empty;
        Password = string.Empty;
        IsActive = true;
        if (clearStatus)
        {
            StatusMessage = string.Empty;
            IsStatusError = false;
        }

        ClearBackendError();

        if (Roles.Count > 0)
        {
            SelectedRoleId = Roles[0].Id;
        }

        OnPropertyChanged(nameof(SaveButtonText));
    }

    private void Back()
    {
        if (!TrySavePendingChanges())
        {
            return;
        }

        _backAction();
    }

    private void SetBackendError(string message)
    {
        BackendErrorMessage = message;
    }

    private void ClearBackendError()
    {
        BackendErrorMessage = string.Empty;
    }
}
