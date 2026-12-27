using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using Calendario.Helpers;
using Calendario.Models;

namespace Calendario.Services;

public class SignatureService
{
    private static readonly JsonSerializerOptions JsonOptions =
        new()
        {
            WriteIndented = true
        };

    #region Read

    public List<Signature> GetAll()
    {
        string path = PathHelper.SignaturesFilePath;

        if (!File.Exists(path))
        {
            return new List<Signature>();
        }

        string json = File.ReadAllText(
            path,
            Encoding.UTF8);

        List<Signature> signatures =
            JsonSerializer.Deserialize<List<Signature>>(
                json,
                JsonOptions)
            ?? new List<Signature>();

        return signatures
            .OrderBy(
                signature => signature.Name,
                StringComparer.CurrentCultureIgnoreCase)
            .ToList();
    }

    public Signature? GetById(Guid id)
    {
        return GetAll()
            .FirstOrDefault(
                signature => signature.Id == id);
    }

    #endregion

    #region Save

    public void Save(Signature signature)
    {
        ArgumentNullException.ThrowIfNull(signature);

        signature.Name = signature.Name.Trim();

        if (string.IsNullOrWhiteSpace(signature.Name))
        {
            throw new ArgumentException(
                "Debe ingresar un nombre para la firma.");
        }

        if (string.IsNullOrWhiteSpace(signature.Content))
        {
            throw new ArgumentException(
                "Debe ingresar el contenido de la firma.");
        }

        List<Signature> signatures = GetAll();

        bool duplicatedName = signatures.Any(
            item =>
                item.Id != signature.Id &&
                string.Equals(
                    item.Name,
                    signature.Name,
                    StringComparison.OrdinalIgnoreCase));

        if (duplicatedName)
        {
            throw new InvalidOperationException(
                "Ya existe una firma con ese nombre.");
        }

        Signature? existingSignature =
            signatures.FirstOrDefault(
                item => item.Id == signature.Id);

        signature.UpdatedAt = DateTime.Now;

        if (existingSignature == null)
        {
            signature.CreatedAt = DateTime.Now;

            signatures.Add(signature);
        }
        else
        {
            existingSignature.Name =
                signature.Name;

            existingSignature.Content =
                signature.Content;

            existingSignature.UpdatedAt =
                signature.UpdatedAt;
        }

        WriteAll(signatures);
    }

    #endregion

    #region Delete

    public void Delete(Guid id)
    {
        List<Signature> signatures = GetAll();

        signatures.RemoveAll(
            signature => signature.Id == id);

        WriteAll(signatures);
    }

    #endregion

    #region Persistence

    private void WriteAll(
        List<Signature> signatures)
    {
        Directory.CreateDirectory(
            PathHelper.LocalSettingsDirectory);

        string path =
            PathHelper.SignaturesFilePath;

        string temporaryPath = Path.Combine(
            PathHelper.LocalSettingsDirectory,
            $"{Guid.NewGuid():N}.tmp");

        try
        {
            string json = JsonSerializer.Serialize(
                signatures,
                JsonOptions);

            File.WriteAllText(
                temporaryPath,
                json,
                new UTF8Encoding(false));

            File.Move(
                temporaryPath,
                path,
                overwrite: true);
        }
        finally
        {
            if (File.Exists(temporaryPath))
            {
                File.Delete(temporaryPath);
            }
        }
    }

    #endregion
}