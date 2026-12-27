using System;

namespace Calendario.Models;

public class Signature
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Name { get; set; } = string.Empty;

    public string Content { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } =
        DateTime.Now;

    public DateTime UpdatedAt { get; set; } =
        DateTime.Now;
}