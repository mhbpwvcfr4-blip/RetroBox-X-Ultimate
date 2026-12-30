
using System;
using System.Collections.Generic;
using System.Linq;

namespace RetroBox.Core;

public class ConsoleInfo
{
    public string Name { get; set; } = "";
    public string PlatformId { get; set; } = "";
    public string[] Extensions { get; set; } = Array.Empty<string>();
}

public class ConsoleRegistry
{
    private readonly List<ConsoleInfo> _consoles = new()
    {
        new ConsoleInfo
        {
            Name = "Nintendo Entertainment System",
            PlatformId = "NES",
            Extensions = new[] { ".nes" }
        },
        new ConsoleInfo
        {
            Name = "Super Nintendo",
            PlatformId = "SNES",
            Extensions = new[] { ".sfc", ".smc" }
        },
        new ConsoleInfo
        {
            Name = "Sega Mega Drive",
            PlatformId = "SEGA",
            Extensions = new[] { ".md", ".gen" }
        },
        new ConsoleInfo
        {
            Name = "Game Boy",
            PlatformId = "GB",
            Extensions = new[] { ".gb" }
        },
        new ConsoleInfo
        {
            Name = "Game Boy Advance",
            PlatformId = "GBA",
            Extensions = new[] { ".gba" }
        }
    };

    public IReadOnlyList<ConsoleInfo> Consoles => _consoles;

    public ConsoleInfo? Detect(string fileName)
    {
        string extension = System.IO.Path
            .GetExtension(fileName)
            .ToLowerInvariant();

        return _consoles.FirstOrDefault(console =>
            console.Extensions.Contains(extension));
    }
}
