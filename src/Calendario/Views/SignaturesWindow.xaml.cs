using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Calendario.Models;
using Calendario.Services;

namespace Calendario.Views;

public partial class SignaturesWindow : Window
{
    #region Fields

    private readonly SignatureService _signatureService =
        new();

    private Signature? _selectedSignature;

    private bool _isRefreshing;

    #endregion

    #region Initialization

    public SignaturesWindow()
    {
        InitializeComponent();

        LoadSignatures();
    }

    #endregion

    #region Signature Management

    private void LoadSignatures(Guid? selectedId = null)
    {
        _isRefreshing = true;

        try
        {
            List<Signature> signatures =
                _signatureService.GetAll();

            SignaturesList.ItemsSource = signatures;

            Signature? selected = selectedId.HasValue
                ? signatures.FirstOrDefault(
                    signature => signature.Id == selectedId.Value)
                : signatures.FirstOrDefault();

            SignaturesList.SelectedItem = selected;

            if (selected is not null)
            {
                LoadSignature(selected);
            }
            else
            {
                ClearEditor();
            }
        }
        catch (Exception ex)
        {
            ShowError(ex.Message);
        }
        finally
        {
            _isRefreshing = false;
        }
    }

    private void LoadSignature(Signature signature)
    {
        _selectedSignature = signature;

        SignatureNameInput.Text = signature.Name;

        SignatureEditor.Text = signature.Content;
    }

    private void ClearEditor()
    {
        _selectedSignature = null;

        SignatureNameInput.Clear();

        SignatureEditor.Clear();
    }

    private void SaveSignature()
    {
        try
        {
            Signature signature = new()
            {
                Id = _selectedSignature?.Id
                    ?? Guid.NewGuid(),

                Name = SignatureNameInput.Text,

                Content = SignatureEditor.Text,

                CreatedAt = _selectedSignature?.CreatedAt
                    ?? DateTime.Now
            };

            _signatureService.Save(signature);

            LoadSignatures(signature.Id);

            MessageBox.Show(
                this,
                "La firma se guardó correctamente.",
                "Firmas",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            ShowError(ex.Message);
        }
    }

    private void DeleteSignature()
    {
        if (_selectedSignature is null)
            return;

        MessageBoxResult confirmation = MessageBox.Show(
            this,
            $"¿Desea eliminar la firma \"{_selectedSignature.Name}\"?",
            "Eliminar firma",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

        if (confirmation != MessageBoxResult.Yes)
            return;

        try
        {
            _signatureService.Delete(
                _selectedSignature.Id);

            LoadSignatures();
        }
        catch (Exception ex)
        {
            ShowError(ex.Message);
        }
    }

    #endregion

    #region UI Events

    private void SignaturesList_SelectionChanged(
        object sender,
        SelectionChangedEventArgs e)
    {
        if (_isRefreshing)
            return;

        if (SignaturesList.SelectedItem is Signature signature)
        {
            LoadSignature(signature);
        }
    }

    private void NewButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        SignaturesList.SelectedIndex = -1;

        ClearEditor();

        SignatureNameInput.Focus();
    }

    private void SaveButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        SaveSignature();
    }

    private void DeleteButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        DeleteSignature();
    }

    private void CloseButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        Close();
    }

    #endregion

    #region Error Handling

    private void ShowError(string message)
    {
        MessageBox.Show(
            this,
            message,
            "Firmas",
            MessageBoxButton.OK,
            MessageBoxImage.Error);
    }

    #endregion
}