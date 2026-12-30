using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using Calendario.Helpers;
using Calendario.Models;
using Calendario.Services;

namespace Calendario.Views;

public partial class MainWindow
{
    #region Persistence Fields

    private readonly AutoSaveService _autoSaveService = new();

    private readonly RecoveryService _recoveryService = new();

    private readonly SemaphoreSlim _saveSemaphore =
        new(1, 1);

    private EntrySnapshot? _currentSnapshot;

    private bool _isSaving;

    private bool _hasConflict;

    private bool _isLoadingEntry;

    private long _contentRevision;

    #endregion

    #region Entry Loading

    private async Task<bool> LoadEntryAsync(
        DateTime date,
        bool createIfMissing = false)
    {
        _isLoadingEntry = true;

        NoteEditor.IsReadOnly = true;

        _synchronizationService.Stop();

        _autoSaveService.Pause();

        StatusBar.SetConnectionStatus(
            ConnectionStatus.Connecting);

        try
        {
            EntrySnapshot snapshot = createIfMissing
                ? await _fileService.EnsureEntryExistsAsync(date)
                : await _fileService.ReadSnapshotAsync(date);

            RecoveryEntry? recovery =
                await _recoveryService.ReadAsync(date);

            _selectedDate = date.Date;

            _currentSnapshot = snapshot;

            _hasConflict = false;

            _contentRevision++;

            _autoSaveService.Reset();

            DayHeader.SetDate(_selectedDate);

            NoteEditor.SetText(snapshot.Content);

            StatusBar.SetConnectionStatus(
                ConnectionStatus.Connected);

            StatusBar.SetStatus("Listo");

            if (recovery is not null)
            {
                await RestoreRecoveryAsync(
                    recovery,
                    snapshot);
            }

            return true;
        }
        catch (UnauthorizedAccessException ex)
        {
            StatusBar.SetConnectionStatus(
                ConnectionStatus.ReadOnly);

            StatusBar.SetStatus(
                $"Acceso denegado: {ex.Message}");

            return false;
        }
        catch (Exception ex)
        {
            StatusBar.SetConnectionStatus(
                ConnectionStatus.Disconnected);

            StatusBar.SetStatus(
                $"Error de lectura: {ex.Message}");

            return false;
        }
        finally
        {
            _isLoadingEntry = false;

            NoteEditor.IsReadOnly =
                _currentSnapshot is null || _isImporting;

            if (_currentSnapshot is not null &&
                !_isImporting &&
                !_isClosing)
            {
                _synchronizationService.Start(
                    _selectedDate);

                if (!_hasConflict)
                    _autoSaveService.Resume();
            }
        }
    }

    #endregion

    #region Content Changes

    private void OnContentChanged(
        object? sender,
        string content)
    {
        if (_isLoadingEntry ||
            _isImporting ||
            _currentSnapshot is null)
        {
            return;
        }

        _contentRevision++;

        _autoSaveService.NotifyContentChanged();

        if (_hasConflict)
        {
            StatusBar.ShowConflict();

            return;
        }

        StatusBar.ShowPendingChanges();
    }

    private async void OnAutoSaveRequested(
        object? sender,
        EventArgs e)
    {
        if (_isLoadingEntry ||
            _isImporting ||
            _isClosing ||
            _isNavigating ||
            _hasConflict)
        {
            return;
        }

        await SavePendingChangesAsync();
    }

    #endregion

    #region Automatic Saving

    private async Task<bool> SavePendingChangesAsync()
    {
        await _saveSemaphore.WaitAsync();

        try
        {
            if (_currentSnapshot is null)
                return !_autoSaveService.HasPendingChanges;

            if (!_autoSaveService.HasPendingChanges)
                return true;

            if (_hasConflict)
            {
                return await ResolveConflictAsync();
            }

            _isSaving = true;

            // Invalidate pending synchronization reads.

            _synchronizationService.Stop();

            EntrySnapshot original = _currentSnapshot;

            string content = NoteEditor.Text;

            long revision = _contentRevision;

            StatusBar.ShowSaving();

            EntrySaveResult result =
                await _fileService.SaveEntryAsync(
                    original,
                    content);

            // Ask before allowing a destructive modification.

            if (result.RequiresConfirmation)
            {
                if (!IsActive ||
                    WindowState == WindowState.Minimized)
                {
                    await SaveRecoveryAsync();

                    StatusBar.SetStatus(
                        "Eliminación pendiente de confirmación.");

                    return false;
                }

                // Never confirm an obsolete edit.

                if (revision != _contentRevision)
                {
                    _autoSaveService.NotifyContentChanged();

                    return false;
                }

                MessageBoxResult confirmation = MessageBox.Show(
                    this,
                    "Se detectó una eliminación importante " +
                    "de contenido.\n\n" +
                    $"Caracteres anteriores: {original.Content.Length}\n" +
                    $"Caracteres actuales: {content.Length}\n\n" +
                    "¿Desea guardar esta modificación?\n\n" +
                    "Sí: guardar los cambios.\n" +
                    "No: restaurar el contenido anterior.\n" +
                    "Cancelar: continuar editando.",
                    "Protección de anotaciones",
                    MessageBoxButton.YesNoCancel,
                    MessageBoxImage.Warning,
                    MessageBoxResult.Cancel);

                if (confirmation == MessageBoxResult.No)
                {
                    NoteEditor.SetText(original.Content);

                    _contentRevision++;

                    _autoSaveService.MarkAsSaved();

                    await DeleteRecoverySafelyAsync(
                        original.Date);

                    StatusBar.SetStatus(
                        "Contenido anterior restaurado.");

                    return true;
                }

                if (confirmation != MessageBoxResult.Yes)
                {
                    await SaveRecoveryAsync();

                    StatusBar.ShowPendingChanges();

                    return false;
                }

                result = await _fileService.SaveEntryAsync(
                    original,
                    content,
                    confirmDestructiveChange: true);
            }

            switch (result.Status)
            {
                case EntrySaveStatus.Saved:

                case EntrySaveStatus.Unchanged:

                    _currentSnapshot = result.Snapshot
                        ?? throw new InvalidOperationException(
                            "No se recibió la versión guardada.");

                    // The user may have continued typing.

                    if (revision != _contentRevision ||
                        NoteEditor.Text != content)
                    {
                        _autoSaveService.NotifyContentChanged();

                        StatusBar.ShowPendingChanges();

                        return false;
                    }

                    _autoSaveService.MarkAsSaved();

                    await DeleteRecoverySafelyAsync(
                        original.Date);

                    if (_autoSaveService.HasPendingChanges)
                    {
                        StatusBar.ShowPendingChanges();

                        return false;
                    }

                    StatusBar.ShowSaved();

                    return true;

                case EntrySaveStatus.Locked:

                    StatusBar.SetConnectionStatus(
                        ConnectionStatus.Locked);

                    await SaveRecoveryAsync();

                    _autoSaveService.ScheduleRetry();

                    return false;

                case EntrySaveStatus.Conflict:

                    _hasConflict = true;

                    _autoSaveService.Pause();

                    await SaveRecoveryAsync();

                    StatusBar.ShowConflict();

                    if (IsActive &&
                        WindowState != WindowState.Minimized)
                    {
                        return await ResolveConflictAsync();
                    }

                    return false;

                case EntrySaveStatus.AccessDenied:

                    StatusBar.SetConnectionStatus(
                        ConnectionStatus.ReadOnly);

                    await SaveRecoveryAsync();

                    _autoSaveService.ScheduleRetry();

                    return false;

                case EntrySaveStatus.StorageUnavailable:

                    StatusBar.SetConnectionStatus(
                        ConnectionStatus.Disconnected);

                    await SaveRecoveryAsync();

                    _autoSaveService.ScheduleRetry();

                    return false;

                default:

                    StatusBar.SetConnectionStatus(
                        ConnectionStatus.Error);

                    await SaveRecoveryAsync();

                    StatusBar.SetStatus(
                        result.ErrorMessage ??
                        "Error durante el guardado.");

                    return false;
            }
        }
        catch (Exception ex)
        {
            StatusBar.SetConnectionStatus(
                ConnectionStatus.Error);

            await SaveRecoveryAsync();

            StatusBar.SetStatus(
                $"Error de guardado: {ex.Message}");

            return false;
        }
        finally
        {
            _isSaving = false;

            if (!_isClosing &&
                !_isImporting &&
                !_isLoadingEntry &&
                !_isNavigating &&
                _currentSnapshot is not null)
            {
                _synchronizationService.Start(
                    _selectedDate);
            }

            _saveSemaphore.Release();
        }
    }

    #endregion

    #region Local Recovery

    private async Task<bool> SaveRecoveryAsync()
    {
        if (_currentSnapshot is null)
            return false;

        try
        {
            await _recoveryService.SaveAsync(
                _currentSnapshot,
                NoteEditor.Text);

            StatusBar.ShowRecoverySaved();

            return true;
        }
        catch (Exception ex)
        {
            StatusBar.SetConnectionStatus(
                ConnectionStatus.Error);

            StatusBar.SetStatus(
                $"No se pudo guardar el borrador: {ex.Message}");

            return false;
        }
    }

    private async Task DeleteRecoverySafelyAsync(
        DateTime date)
    {
        try
        {
            await _recoveryService.DeleteAsync(date);
        }
        catch (Exception ex)
        {
            StatusBar.SetStatus(
                $"No se pudo eliminar el borrador: {ex.Message}");
        }
    }

    private async Task RestoreRecoveryAsync(
        RecoveryEntry recovery,
        EntrySnapshot current)
    {
        // The pending content has already been saved.

        if (recovery.PendingContent == current.Content &&
            current.Exists)
        {
            await DeleteRecoverySafelyAsync(
                current.Date);

            return;
        }

        bool externalChanges =
            recovery.OriginalContent != current.Content ||
            recovery.OriginalFileExists != current.Exists;

        NoteEditor.SetText(
            recovery.PendingContent);

        _contentRevision++;

        _autoSaveService.NotifyContentChanged();

        if (externalChanges)
        {
            _hasConflict = true;

            _autoSaveService.Pause();

            StatusBar.ShowConflict();

            MessageBox.Show(
                this,
                "Se encontró un borrador local pendiente y " +
                "una versión diferente en el almacenamiento.\n\n" +
                "El borrador se ha recuperado sin sobrescribir " +
                "la versión compartida.",
                "Recuperación de anotaciones",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            return;
        }

        StatusBar.SetStatus(
            "Borrador local recuperado.");
    }

    #endregion

    #region Conflict Management

    private async Task<bool> ResolveConflictAsync()
    {
        if (_currentSnapshot is null)
            return false;

        if (!IsActive ||
            WindowState == WindowState.Minimized)
        {
            return false;
        }

        bool previousReadOnly = NoteEditor.IsReadOnly;

        NoteEditor.IsReadOnly = true;

        try
        {
            if (!await SaveRecoveryAsync())
                return false;

            MessageBoxResult response = MessageBox.Show(
                this,
                "Otro equipo modificó esta anotación.\n\n" +
                "Tus cambios no fueron enviados al archivo " +
                "compartido.\n\n" +
                "¿Deseás conservar una copia local independiente " +
                "y cargar la versión del servidor?\n\n" +
                "Si seleccionás No, continuarás viendo tu borrador.",
                "Conflicto de anotaciones",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning,
                MessageBoxResult.No);

            if (response != MessageBoxResult.Yes)
            {
                StatusBar.ShowConflict();

                return false;
            }

            string recoveryPath =
                PathHelper.GetRecoveryPath(
                    _currentSnapshot.Date);

            string conflictPath = Path.Combine(
                PathHelper.RecoveryDirectory,
                $"{_currentSnapshot.Date:yyyy-MM-dd}" +
                $"-conflict-{Guid.NewGuid():N}.json");

            // Keep a separate copy before loading remote content.

            await Task.Run(
                () => File.Copy(
                    recoveryPath,
                    conflictPath,
                    overwrite: false));

            EntrySnapshot remote =
                await _fileService.ReadSnapshotAsync(
                    _currentSnapshot.Date);

            NoteEditor.SetText(remote.Content);

            _currentSnapshot = remote;

            _contentRevision++;

            _hasConflict = false;

            _autoSaveService.Reset();

            _autoSaveService.Resume();

            await DeleteRecoverySafelyAsync(remote.Date);

            StatusBar.SetConnectionStatus(
                ConnectionStatus.Connected);

            StatusBar.SetStatus(
                "Versión compartida recuperada.");

            MessageBox.Show(
                this,
                "Se ha conservado una copia de tus cambios en:\n\n" +
                conflictPath,
                "Copia local de recuperación",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            return true;
        }
        catch (Exception ex)
        {
            StatusBar.ShowConflict();

            MessageBox.Show(
                this,
                $"No se pudo resolver el conflicto.\n\n{ex.Message}",
                "Conflicto de anotaciones",
                MessageBoxButton.OK,
                MessageBoxImage.Error);

            return false;
        }
        finally
        {
            NoteEditor.IsReadOnly = previousReadOnly;
        }
    }

    #endregion
}