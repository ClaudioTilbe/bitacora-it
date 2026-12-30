using System;
using System.Threading;
using System.Threading.Tasks;
using Calendario.Models;

namespace Calendario.Services;

public sealed class SynchronizationService : IDisposable
{
    #region Constants

    private const int SynchronizationIntervalSeconds = 2;

    #endregion

    #region Fields

    private readonly FileService _fileService;

    private readonly SemaphoreSlim _checkSemaphore =
        new(1, 1);

    private CancellationTokenSource? _cancellation;

    private DateTime _selectedDate;

    private long _generation;

    private bool _disposed;

    #endregion

    #region Events

    public event EventHandler<EntrySnapshot>? SnapshotReceived;

    public event EventHandler<string>? SynchronizationFailed;

    #endregion

    #region Properties

    public bool IsRunning =>
        _cancellation is not null &&
        !_cancellation.IsCancellationRequested;

    public DateTime SelectedDate =>
        _selectedDate;

    #endregion

    #region Initialization

    public SynchronizationService(
        FileService fileService)
    {
        ArgumentNullException.ThrowIfNull(fileService);

        _fileService = fileService;
    }

    #endregion

    #region Synchronization Management

    public void Start(DateTime date)
    {
        ObjectDisposedException.ThrowIf(
            _disposed,
            this);

        Stop();

        _selectedDate = date.Date;

        _cancellation = new CancellationTokenSource();

        long generation = ++_generation;

        _ = RunAsync(
            _selectedDate,
            generation,
            _cancellation);
    }

    public void Stop()
    {
        _generation++;

        CancellationTokenSource? cancellation =
            _cancellation;

        _cancellation = null;

        cancellation?.Cancel();
    }

    public async Task CheckNowAsync()
    {
        if (_disposed ||
            _cancellation is null)
        {
            return;
        }

        await CheckForChangesAsync(
            _selectedDate,
            _generation,
            _cancellation.Token);
    }

    #endregion

    #region Synchronization Loop

    private async Task RunAsync(
        DateTime date,
        long generation,
        CancellationTokenSource cancellation)
    {
        CancellationToken token = cancellation.Token;

        try
        {
            using PeriodicTimer timer = new(
                TimeSpan.FromSeconds(
                    SynchronizationIntervalSeconds));

            while (await timer.WaitForNextTickAsync(token))
            {
                await CheckForChangesAsync(
                    date,
                    generation,
                    token);
            }
        }
        catch (OperationCanceledException)
            when (token.IsCancellationRequested)
        {
            // Synchronization stopped normally.
        }
        finally
        {
            if (ReferenceEquals(_cancellation, cancellation))
            {
                _cancellation = null;
            }

            cancellation.Dispose();
        }
    }

    #endregion

    #region Change Detection

    private async Task CheckForChangesAsync(
        DateTime date,
        long generation,
        CancellationToken cancellationToken)
    {
        bool acquired = false;

        try
        {
            // Prevent overlapping synchronization operations.

            acquired = await _checkSemaphore.WaitAsync(
                0,
                cancellationToken);

            if (!acquired)
                return;

            EntrySnapshot snapshot =
                await _fileService.ReadSnapshotAsync(
                    date,
                    cancellationToken);

            // Ignore obsolete synchronization results.

            if (_disposed ||
                cancellationToken.IsCancellationRequested ||
                generation != _generation)
            {
                return;
            }

            SnapshotReceived?.Invoke(
                this,
                snapshot);
        }
        catch (OperationCanceledException)
            when (cancellationToken.IsCancellationRequested)
        {
            // Navigation or application shutdown.
        }
        catch (Exception ex)
        {
            if (_disposed ||
                cancellationToken.IsCancellationRequested ||
                generation != _generation)
            {
                return;
            }

            SynchronizationFailed?.Invoke(
                this,
                ex.Message);
        }
        finally
        {
            if (acquired)
                _checkSemaphore.Release();
        }
    }

    #endregion

    #region Dispose

    public void Dispose()
    {
        if (_disposed)
            return;

        _disposed = true;

        Stop();
    }

    #endregion
}