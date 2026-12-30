using System;
using RetroBox.Library;

namespace RetroBox.UI;

public class CoverDisplay
{
    public string? GetCoverPath(Game game)
    {
        if (string.IsNullOrWhiteSpace(game.CoverPath))
            return null;

        return game.CoverPath;
    }

    public bool HasCover(Game game)
    {
        return !string.IsNullOrWhiteSpace(game.CoverPath);
    }
}