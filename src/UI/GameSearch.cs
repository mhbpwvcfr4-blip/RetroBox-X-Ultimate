using System;
using System.Collections.Generic;
using System.Linq;
using RetroBox.Library;

namespace RetroBox.UI;

public class GameSearch
{
    public List<Game> Search(
        IEnumerable<Game> games,
        string query)
    {
        if (string.IsNullOrWhiteSpace(query))
            return games.ToList();

        return games
            .Where(game =>
                game.Title.Contains(
                    query,
                    StringComparison.OrdinalIgnoreCase))
            .ToList();
    }
}