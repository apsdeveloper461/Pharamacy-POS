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
        if (string.IsNullOrWhiteSpace(Username))
        {
            StatusMessage = "Username is required.";
            return;
        }

        try
        {
            if (SelectedUser is null)
            {
                var newUser = _userService.AddUser(Username, "123456", SelectedRoleId);
                Users.Add(newUser);
                SelectedUser = newUser;
                StatusMessage = "User created successfully.";
                return;
            }

            var updated = _userService.UpdateUser(SelectedUser.Id, Username, SelectedRoleId, IsActive);
            SelectedUser.Username = updated.Username;
            SelectedUser.RoleId = updated.RoleId;
            SelectedUser.IsActive = updated.IsActive;
            if (updated.Role is not null)
            {
                SelectedUser.Role = updated.Role;
            }

            OnPropertyChanged(nameof(Users));
            StatusMessage = "User updated successfully.";
        }
        catch (Exception ex)
        {
            StatusMessage = ex.Message;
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
        IsActive = true;
        StatusMessage = string.Empty;

        if (Roles.Count > 0)
        {
            SelectedRoleId = Roles[0].Id;
        }
    }

    private void Back()
    {
        _backAction();
    }
}
