
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace RetroBox.Library;

public class GameStorage
{
    private readonly string _storagePath;

    public GameStorage(string storagePath)
    {
        _storagePath = storagePath;
    }

    public void Save(IReadOnlyList<Game> games)
    {
        string? directory = Path.GetDirectoryName(_storagePath);

        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        string json = JsonSerializer.Serialize(
            games,
            new JsonSerializerOptions
            {
                WriteIndented = true
            });

        File.WriteAllText(_storagePath, json);
    }

    public List<Game> Load()
    {
        if (!File.Exists(_storagePath))
            return new List<Game>();

        string json = File.ReadAllText(_storagePath);

        return JsonSerializer.Deserialize<List<Game>>(json)
            ?? new List<Game>();
    }
}
