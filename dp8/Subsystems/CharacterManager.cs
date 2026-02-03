namespace dp8.Subsystems;

/// <summary>
/// Subsystém pro inicializaci herních postav.
/// Vytvořen studentem B - používá jiné názvy metod a parametry.
/// </summary>
public class CharacterManager
{
    private int _maxCharacters;
    private List<string> _loadedCharacters = new();

    public CharacterManager(int maxCharacters = 10)
    {
        _maxCharacters = maxCharacters;
    }

    /// <summary>
    /// Inicializuje hlavní postavu hráče.
    /// </summary>
    /// <param name="playerName">Jméno hráče</param>
    /// <param name="characterClass">Třída postavy</param>
    public void InitPlayer(string playerName, string characterClass)
    {
        Console.WriteLine($"[CharacterManager] Inicializuji hráče: {playerName} ({characterClass})");
        _loadedCharacters.Add(playerName);
        Console.WriteLine($"[CharacterManager] Hráč '{playerName}' připraven.");
    }

    /// <summary>
    /// Spawne NPC postavy pro danou misi.
    /// </summary>
    /// <param name="missionId">ID mise</param>
    /// <returns>Počet vytvořených NPC</returns>
    public int SpawnNPCsForMission(int missionId)
    {
        Console.WriteLine($"[CharacterManager] Vytvářím NPC pro misi #{missionId}...");
        
        // Simulace vytváření NPC
        int npcCount = new Random().Next(3, 8);
        for (int i = 0; i < npcCount; i++)
        {
            _loadedCharacters.Add($"NPC_{i}");
        }
        
        Console.WriteLine($"[CharacterManager] Vytvořeno {npcCount} NPC postav.");
        return npcCount;
    }

    /// <summary>
    /// Vrátí seznam všech načtených postav.
    /// </summary>
    public List<string> GetAllCharacters() => _loadedCharacters;
}
