using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections;
using System.ComponentModel;

namespace PharmaCare.ViewModels;

/// <summary>
/// Base class for all ViewModels using CommunityToolkit.MVVM.
/// Implements INotifyPropertyChanged and INotifyDataErrorInfo for validation.
/// </summary>
public class BaseViewModel : ObservableObject, INotifyDataErrorInfo
{
    private readonly Dictionary<string, List<string>> _errors = new();

    public BaseViewModel()
    {
        HasErrors = false;
    }

    /// <summary>
    /// Indicates if the view model has any validation errors.
    /// </summary>
    public bool HasErrors { get; private set; }

    public event EventHandler<DataErrorsChangedEventArgs>? ErrorsChanged;

    /// <summary>
    /// Gets all errors for a specific property.
    /// </summary>
    public IEnumerable GetErrors(string? propertyName)
    {
        if (string.IsNullOrEmpty(propertyName))
            return _errors.Values.SelectMany(e => e).Cast<object>().ToList();

        return _errors.TryGetValue(propertyName, out var errors) ? errors.Cast<object>().ToList() : new List<object>();
    }

    /// <summary>
    /// Adds an error message for a property.
    /// </summary>
    protected void AddError(string propertyName, string error)
    {
        if (!_errors.ContainsKey(propertyName))
            _errors[propertyName] = new List<string>();

        if (!_errors[propertyName].Contains(error))
            _errors[propertyName].Add(error);

        HasErrors = _errors.Values.Any(e => e.Count > 0);
        ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(propertyName));
    }

    /// <summary>
    /// Clears all errors for a property.
    /// </summary>
    protected void ClearErrors(string propertyName)
    {
        if (_errors.Remove(propertyName))
        {
            HasErrors = _errors.Values.Any(e => e.Count > 0);
            ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(propertyName));
        }
    }

    /// <summary>
    /// Clears all errors across all properties.
    /// </summary>
    protected void ClearAllErrors()
    {
        var properties = _errors.Keys.ToList();
        _errors.Clear();
        HasErrors = false;

        foreach (var prop in properties)
            ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(prop));
    }
}
