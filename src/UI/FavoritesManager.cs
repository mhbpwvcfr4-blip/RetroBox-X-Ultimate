using System.Collections.Generic;
using System.Linq;
using RetroBox.Library;

namespace RetroBox.UI;

public class FavoritesManager
{
    public List<Game> GetFavorites(IEnumerable<Game> games)
    {
        return games
            .Where(game => game.IsFavorite)
            .ToList();
    }

    public void AddFavorite(Game game)
    {
        game.IsFavorite = true;
    }

    public void RemoveFavorite(Game game)
    {
        game.IsFavorite = false;
    }
}