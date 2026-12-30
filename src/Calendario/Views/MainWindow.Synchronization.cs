using System;
using System.Windows;
using Calendario.Models;
using Calendario.Services;

namespace Calendario.Views;

public partial class MainWindow
{
    #region Synchronization Fields

    private readonly SynchronizationService _synchronizationService;

    #endregion

    #region Synchronization Events

    private void OnSnapshotReceived(
        object? sender,
        EntrySnapshot snapshot)
    {
        if (_isClosing ||
            _isLoadingEntry ||
            _isImporting ||
            _isSaving ||
            _isNavigating ||
            _currentSnapshot is null)
        {
            return;
        }

        // Ignore results from previously selected dates.

        if (snapshot.Date != _selectedDate)
            return;

        if (_hasConflict)
        {
            StatusBar.ShowConflict();

            return;
        }

        bool changed = FileService.HasExternalChanges(
            _currentSnapshot,
            snapshot);

        if (!changed)
        {
            if (!_autoSaveService.HasPendingChanges)
            {
                StatusBar.SetConnectionStatus(
                    ConnectionStatus.Connected);
            }

            return;
        }

        // Preserve local modifications.

        if (_autoSaveService.HasPendingChanges)
        {
            if (snapshot.Exists &&
                snapshot.Content == NoteEditor.Text)
            {
                _currentSnapshot = snapshot;

                _autoSaveService.MarkAsSaved();

                StatusBar.ShowSynchronized();

                return;
            }

            _hasConflict = true;

            _autoSaveService.Pause();

            StatusBar.ShowConflict();

            _ = SaveRecoveryAsync();

            return;
        }

        // Do not silently clear an existing document.

        if (_currentSnapshot.Exists &&
            !snapshot.Exists)
        {
            StatusBar.SetConnectionStatus(
                ConnectionStatus.Error);

            StatusBar.SetStatus(
                "El archivo compartido ya no está disponible.");

            return;
        }

        // Update the editor without triggering automatic saving.

        _currentSnapshot = snapshot;

        _contentRevision++;

        NoteEditor.UpdateExternalContent(
            snapshot.Content);

        StatusBar.SetConnectionStatus(
            ConnectionStatus.Connected);

        if (!_isSearchVisible)
        {
            StatusBar.ShowSynchronized();
        }
    }

    private void OnSynchronizationFailed(
        object? sender,
        string message)
    {
        if (_isClosing ||
            _isLoadingEntry ||
            _isImporting ||
            _isNavigating)
        {
            return;
        }

        StatusBar.SetConnectionStatus(
            ConnectionStatus.Disconnected);

        if (!_isSearchVisible)
        {
            StatusBar.SetStatus(
                "Sin conexión al almacenamiento.");
        }
    }

    #endregion

    #region Window Activation

    private async void OnWindowActivated(
        object? sender,
        EventArgs e)
    {
        if (_isClosing ||
            _isLoadingEntry ||
            _isImporting ||
            _isNavigating ||
            _isSaving ||
            _currentSnapshot is null)
        {
            return;
        }

        await _synchronizationService.CheckNowAsync();

        if (_autoSaveService.HasPendingChanges &&
            !_hasConflict &&
            !_isClosing &&
            !_isNavigating &&
            !_isSaving)
        {
            _autoSaveService.RequestImmediateSave();
        }
    }

    #endregion
}