
using System;
using System.IO;
using System.Threading.Tasks;

namespace RetroBox.Core;

public class RomManager
{
    private readonly ConsoleRegistry _registry;

    public RomManager(ConsoleRegistry registry)
    {
        _registry = registry;
    }

    public async Task<ConsoleInfo?> ImportAsync(
        string sourcePath,
        string destinationFolder)
    {
        if (!File.Exists(sourcePath))
            throw new FileNotFoundException(
                "ROM file not found.",
                sourcePath);

        var console = _registry.Detect(sourcePath);

        if (console == null)
            return null;

        Directory.CreateDirectory(destinationFolder);

        string destinationPath = Path.Combine(
            destinationFolder,
            Path.GetFileName(sourcePath));

        await using var source = File.OpenRead(sourcePath);
        await using var destination = File.Create(destinationPath);

        await source.CopyToAsync(destination);

        return console;
    }
}
