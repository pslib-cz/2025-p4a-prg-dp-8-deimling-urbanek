namespace dp8.Subsystems;

/// <summary>
/// Subsystém pro načítání herní mapy.
/// Vytvořen studentem A - má specifické rozhraní.
/// </summary>
public class MapLoader
{
    private readonly string _mapDirectory;

    public MapLoader(string mapDirectory = "maps/")
    {
        _mapDirectory = mapDirectory;
    }

    /// <summary>
    /// Načte mapu podle názvu.
    /// </summary>
    /// <param name="mapName">Název souboru mapy</param>
    /// <returns>True pokud se načtení podařilo</returns>
    /// <exception cref="FileNotFoundException">Mapa nebyla nalezena</exception>
    public bool LoadMapFromFile(string mapName)
    {
        Console.WriteLine($"[MapLoader] Načítám mapu: {_mapDirectory}{mapName}");
        
        // Simulace načítání
        Thread.Sleep(100);
        
        // Dummy validace
        if (string.IsNullOrEmpty(mapName))
        {
            throw new FileNotFoundException("Mapa nebyla nalezena!");
        }

        Console.WriteLine($"[MapLoader] Mapa '{mapName}' úspěšně načtena.");
        return true;
    }

    /// <summary>
    /// Vrátí informace o aktuálně načtené mapě.
    /// </summary>
    public string GetMapInfo()
    {
        return "Mapa: Level1 | Velikost: 1024x768 | Objekty: 42";
    }
}
