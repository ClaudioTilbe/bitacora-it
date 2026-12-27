using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Calendario.Models;
using Calendario.Services;

namespace Calendario.Controls;

public partial class NoteEditorControl : UserControl
{
    #region Fields

    private bool _isUpdatingContent;

    private readonly SignatureService _signatureService =
        new();

    #endregion

    #region Events

    public event EventHandler<string>? ContentChanged;

    #endregion

    #region Properties

    public string Text => Editor.Text;

    public bool IsReadOnly
    {
        get => Editor.IsReadOnly;

        set => Editor.IsReadOnly = value;
    }

    #endregion

    #region Initialization

    public NoteEditorControl()
    {
        InitializeComponent();
    }

    #endregion

    #region Focus Management

    public void FocusEditor()
    {
        if (Editor.IsReadOnly ||
            !Editor.IsEnabled ||
            !Editor.IsVisible)
        {
            return;
        }

        Editor.Focus();

        Keyboard.Focus(Editor);
    }

    #endregion

    #region Content Management

    public void SetText(string content)
    {
        if (Editor.Text == content)
            return;

        _isUpdatingContent = true;

        try
        {
            Editor.Text = content;

            // Reset caret position.

            Editor.CaretIndex = 0;

            // Reset scroll position.

            Editor.ScrollToHome();
        }
        finally
        {
            _isUpdatingContent = false;
        }
    }

    public void InsertText(string text)
    {
        if (IsReadOnly ||
            string.IsNullOrEmpty(text))
        {
            return;
        }

        // Get the current insertion position.

        int position = Editor.SelectionStart;

        // Replace the current selection or insert text.

        Editor.SelectedText = text;

        // Move the caret after the inserted content.

        Editor.Select(position + text.Length, 0);

        // Restore editor focus.

        FocusEditor();
    }

    #endregion

    #region Context Menu

    private void EditorContextMenu_Opened(
        object sender,
        RoutedEventArgs e)
    {
        // Remove previously loaded signatures.

        InsertSignatureMenu.Items.Clear();

        // Disable signature insertion in read-only mode.

        InsertSignatureMenu.IsEnabled = !IsReadOnly;

        if (IsReadOnly)
            return;

        try
        {
            // Load the available signatures.

            List<Signature> signatures =
                _signatureService.GetAll();

            // Display an empty state when no signatures exist.

            if (signatures.Count == 0)
            {
                InsertSignatureMenu.Items.Add(
                    new MenuItem
                    {
                        Header = "No hay firmas disponibles",

                        IsEnabled = false,

                        Style = (Style)FindResource(
                            "EditorMenuItemStyle")
                    });

                return;
            }

            // Create a menu item for each signature.

            foreach (Signature signature in signatures)
            {
                MenuItem menuItem = new()
                {
                    Header = signature.Name,

                    Tag = signature,

                    Style = (Style)FindResource(
                        "EditorMenuItemStyle")
                };

                menuItem.Click += SignatureMenuItem_Click;

                InsertSignatureMenu.Items.Add(menuItem);
            }
        }
        catch (Exception ex)
        {
            // Display an error without interrupting the editor.

            InsertSignatureMenu.Items.Clear();

            InsertSignatureMenu.Items.Add(
                new MenuItem
                {
                    Header = "No se pudieron cargar las firmas",

                    IsEnabled = false,

                    ToolTip = ex.Message,

                    Style = (Style)FindResource(
                        "EditorMenuItemStyle")
                });
        }
    }

    private void SignatureMenuItem_Click(
        object sender,
        RoutedEventArgs e)
    {
        if (IsReadOnly)
            return;

        if (sender is MenuItem menuItem &&
            menuItem.Tag is Signature signature)
        {
            InsertText(signature.Content);

            e.Handled = true;
        }
    }

    #endregion

    #region Editor Events

    private void Editor_TextChanged(
        object sender,
        TextChangedEventArgs e)
    {
        if (_isUpdatingContent)
            return;

        ContentChanged?.Invoke(this, Text);
    }

    #endregion
}