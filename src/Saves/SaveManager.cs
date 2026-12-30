
using System;
using System.Collections.Generic;
using System.Linq;

namespace RetroBox.Saves;

public class SaveManager
{
    private readonly List<SaveData> _saves = new();

    public IReadOnlyList<SaveData> Saves => _saves;

    public void AddSave(SaveData save)
    {
        if (save == null)
            throw new ArgumentNullException(nameof(save));

        _saves.RemoveAll(s =>
            s.GameId == save.GameId &&
            s.Slot == save.Slot);

        _saves.Add(save);
    }

    public SaveData? GetSave(string gameId, int slot)
    {
        return _saves.FirstOrDefault(s =>
            s.GameId == gameId &&
            s.Slot == slot);
    }

    public bool DeleteSave(string gameId, int slot)
    {
        return _saves.RemoveAll(s =>
            s.GameId == gameId &&
            s.Slot == slot) > 0;
    }

    public IReadOnlyList<SaveData> GetGameSaves(string gameId)
    {
        return _saves
            .Where(s => s.GameId == gameId)
            .ToList();
    }
}
