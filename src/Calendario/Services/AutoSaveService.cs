using System;
using System.Windows.Threading;

namespace Calendario.Services;

public sealed class AutoSaveService : IDisposable
{
    #region Constants

    private const int DebounceMilliseconds = 700;

    private const int MaximumDelaySeconds = 5;

    #endregion

    #region Fields

    private readonly DispatcherTimer _debounceTimer;

    private readonly DispatcherTimer _maximumDelayTimer;

    private bool _disposed;

    #endregion

    #region Events

    public event EventHandler? SaveRequested;

    #endregion

    #region Properties

    public bool HasPendingChanges { get; private set; }

    public bool IsEnabled { get; private set; } = true;

    #endregion

    #region Initialization

    public AutoSaveService()
    {
        _debounceTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(
                DebounceMilliseconds)
        };

        _maximumDelayTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(
                MaximumDelaySeconds)
        };

        _debounceTimer.Tick += OnDebounceTimerTick;

        _maximumDelayTimer.Tick += OnMaximumDelayTimerTick;
    }

    #endregion

    #region Change Management

    public void NotifyContentChanged()
    {
        ObjectDisposedException.ThrowIf(
            _disposed,
            this);

        HasPendingChanges = true;

        if (!IsEnabled)
            return;

        // Restart the inactivity timer.

        _debounceTimer.Stop();

        _debounceTimer.Start();

        // Start the maximum delay timer only once.

        if (!_maximumDelayTimer.IsEnabled)
        {
            _maximumDelayTimer.Start();
        }
    }

    public void MarkAsSaved()
    {
        HasPendingChanges = false;

        StopTimers();
    }

    public void ScheduleRetry()
    {
        if (_disposed ||
            !IsEnabled ||
            !HasPendingChanges)
        {
            return;
        }

        StopTimers();

        _maximumDelayTimer.Start();
    }

    public void RequestImmediateSave()
    {
        if (_disposed ||
            !IsEnabled ||
            !HasPendingChanges)
        {
            return;
        }

        RequestSave();
    }

    #endregion

    #region Timer Management

    public void Pause()
    {
        IsEnabled = false;

        StopTimers();
    }

    public void Resume()
    {
        ObjectDisposedException.ThrowIf(
            _disposed,
            this);

        IsEnabled = true;

        if (HasPendingChanges)
        {
            NotifyContentChanged();
        }
    }

    public void Reset()
    {
        StopTimers();

        HasPendingChanges = false;
    }

    private void StopTimers()
    {
        _debounceTimer.Stop();

        _maximumDelayTimer.Stop();
    }

    #endregion

    #region Timer Events

    private void OnDebounceTimerTick(
        object? sender,
        EventArgs e)
    {
        RequestSave();
    }

    private void OnMaximumDelayTimerTick(
        object? sender,
        EventArgs e)
    {
        RequestSave();
    }

    private void RequestSave()
    {
        StopTimers();

        if (!IsEnabled ||
            !HasPendingChanges)
        {
            return;
        }

        SaveRequested?.Invoke(
            this,
            EventArgs.Empty);
    }

    #endregion

    #region Dispose

    public void Dispose()
    {
        if (_disposed)
            return;

        _disposed = true;

        StopTimers();

        _debounceTimer.Tick -= OnDebounceTimerTick;

        _maximumDelayTimer.Tick -= OnMaximumDelayTimerTick;
    }

    #endregion
}