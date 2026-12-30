
using System;
using System.Collections.Generic;
using System.Linq;

namespace RetroBox.Library;

public class GameLibrary
{
    private readonly List<Game> _games = new();

    public IReadOnlyList<Game> Games => _games;

    public void AddGame(Game game)
    {
        if (game == null)
            throw new ArgumentNullException(nameof(game));

        if (_games.Any(g => g.Id == game.Id))
            return;

        _games.Add(game);
    }

    public bool RemoveGame(string id)
    {
        var game = _games.FirstOrDefault(g => g.Id == id);

        if (game == null)
            return false;

        return _games.Remove(game);
    }

    public Game? FindGame(string title)
    {
        return _games.FirstOrDefault(
            g => g.Title.Equals(
                title,
                StringComparison.OrdinalIgnoreCase
            )
        );
    }

    public void ToggleFavorite(string id)
    {
        var game = _games.FirstOrDefault(g => g.Id == id);

        if (game != null)
            game.IsFavorite = !game.IsFavorite;
    }

    public IReadOnlyList<Game> GetFavorites()
    {
        return _games.Where(g => g.IsFavorite).ToList();
    }

    public IReadOnlyList<Game> GetByPlatform(string platform)
    {
        return _games
            .Where(g => g.Platform.Equals(
                platform,
                StringComparison.OrdinalIgnoreCase))
            .ToList();
    }
}
