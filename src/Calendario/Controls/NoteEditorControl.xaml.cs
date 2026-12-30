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

    private readonly SignatureService _signatureService = new();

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

    public bool HasEditorFocus =>
        Editor.IsKeyboardFocusWithin;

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

    public void SetText(
        string content,
        bool preservePosition = false)
    {
        content ??= string.Empty;

        if (preservePosition && Editor.Text == content)
            return;

        int selectionStart = Editor.SelectionStart;

        int selectionLength = Editor.SelectionLength;

        double verticalOffset = Editor.VerticalOffset;

        double horizontalOffset = Editor.HorizontalOffset;

        bool undoEnabled = Editor.IsUndoEnabled;

        _isUpdatingContent = true;

        try
        {
            // Clear undo history when loading external content.

            Editor.IsUndoEnabled = false;

            Editor.Text = content;

            if (preservePosition)
            {
                int safeStart = Math.Min(
                    selectionStart,
                    Editor.Text.Length);

                int safeLength = Math.Min(
                    selectionLength,
                    Editor.Text.Length - safeStart);

                Editor.Select(
                    safeStart,
                    safeLength);

                Editor.ScrollToVerticalOffset(
                    verticalOffset);

                Editor.ScrollToHorizontalOffset(
                    horizontalOffset);
            }
            else
            {
                Editor.Select(0, 0);

                Editor.ScrollToHome();
            }
        }
        finally
        {
            Editor.IsUndoEnabled = undoEnabled;

            _isUpdatingContent = false;
        }
    }

    public void UpdateExternalContent(string content)
    {
        SetText(
            content,
            preservePosition: true);
    }

    public void InsertText(string text)
    {
        if (IsReadOnly ||
            string.IsNullOrEmpty(text))
        {
            return;
        }

        int position = Editor.SelectionStart;

        Editor.SelectedText = text;

        Editor.Select(
            position + text.Length,
            0);

        FocusEditor();
    }

    #endregion

    #region Context Menu

    private void EditorContextMenu_Opened(
        object sender,
        RoutedEventArgs e)
    {
        InsertSignatureMenu.Items.Clear();

        InsertSignatureMenu.IsEnabled = !IsReadOnly;

        if (IsReadOnly)
            return;

        try
        {
            List<Signature> signatures =
                _signatureService.GetAll();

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