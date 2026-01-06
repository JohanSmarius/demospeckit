using Blazored.LocalStorage;

namespace TodoApp.Services;

/// <summary>
/// Service for synchronizing todo list changes across browser tabs using storage events.
/// </summary>
public class StorageSyncService : IDisposable
{
    private readonly ILocalStorageService _localStorage;
    private readonly List<Func<Task>> _changeHandlers = new();
    private bool _isSubscribed;

    public StorageSyncService(ILocalStorageService localStorage)
    {
        _localStorage = localStorage;
    }

    /// <summary>
    /// Subscribe to storage change events.
    /// </summary>
    public void SubscribeToChanges(Func<Task> changeHandler)
    {
        _changeHandlers.Add(changeHandler);
        
        if (!_isSubscribed)
        {
            _localStorage.Changed += OnStorageChanged;
            _isSubscribed = true;
        }
    }

    /// <summary>
    /// Unsubscribe from storage change events.
    /// </summary>
    public void Unsubscribe(Func<Task> changeHandler)
    {
        _changeHandlers.Remove(changeHandler);
    }

    private async void OnStorageChanged(object? sender, ChangedEventArgs args)
    {
        if (args.Key == "todos")
        {
            foreach (var handler in _changeHandlers)
            {
                await handler();
            }
        }
    }

    public void Dispose()
    {
        if (_isSubscribed)
        {
            _localStorage.Changed -= OnStorageChanged;
        }
        _changeHandlers.Clear();
    }
}
