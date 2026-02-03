using dp8.Subsystems;

namespace dp8;

/// <summary>
/// Fasáda pro spuštění herní mise.
/// Zjednodušuje práci s komplexními subsystémy a poskytuje jednotné rozhraní.
/// </summary>
public class GameMissionFacade
{
    // Subsystémy jsou veřejné pro pokročilé uživatele
    public MapLoader Map { get; }
    public CharacterManager Characters { get; }
    public InventorySystem Inventory { get; }
    public AudioEngine Audio { get; }
    public HudController Hud { get; }

    /// <summary>
    /// Vytvoří novou instanci fasády s výchozími subsystémy.
    /// </summary>
    public GameMissionFacade()
    {
        Map = new MapLoader();
        Characters = new CharacterManager();
        Inventory = new InventorySystem();
        Audio = new AudioEngine();
        Hud = new HudController();
    }

    /// <summary>
    /// Vytvoří instanci fasády s vlastními subsystémy (pro testování nebo vlastní konfigurace).
    /// </summary>
    public GameMissionFacade(
        MapLoader map,
        CharacterManager characters,
        InventorySystem inventory,
        AudioEngine audio,
        HudController hud)
    {
        Map = map;
        Characters = characters;
        Inventory = inventory;
        Audio = audio;
        Hud = hud;
    }

    /// <summary>
    /// Spustí kompletní herní misi jedním příkazem.
    /// Tato metoda orchestruje všechny subsystémy ve správném pořadí.
    /// </summary>
    /// <param name="missionId">ID mise</param>
    /// <param name="mapName">Název mapy</param>
    /// <param name="playerName">Jméno hráče</param>
    /// <param name="playerClass">Třída postavy hráče</param>
    /// <returns>True pokud se mise úspěšně spustila</returns>
    public bool LaunchMission(int missionId, string mapName, string playerName, string playerClass = "Voják")
    {
        Console.WriteLine("\n" + new string('=', 50));
        Console.WriteLine($"  SPOUŠTÍM MISI #{missionId}");
        Console.WriteLine(new string('=', 50) + "\n");

        try
        {
            // 1. Načtení mapy
            if (!Map.LoadMapFromFile(mapName))
            {
                Console.WriteLine("CHYBA: Nepodařilo se načíst mapu!");
                return false;
            }

            // 2. Inicializace postav
            Characters.InitPlayer(playerName, playerClass);
            Characters.SpawnNPCsForMission(missionId);

            // 3. Kontrola a příprava inventáře
            var inventoryResult = Inventory.CheckAndPrepare(requiredSlots: 5);
            if (inventoryResult != InventorySystem.InventoryResult.Success)
            {
                Console.WriteLine($"CHYBA: Problém s inventářem (kód: {inventoryResult})");
                return false;
            }
            Inventory.AddDefaultMissionItems();

            // 4. Spuštění audio
            Audio.Initialize(volume: 0.7f, enableSurround: true);
            Audio.StartMissionAmbience($"ambient_mission_{missionId}");

            // 5. Nastavení HUD
            Hud.WithHealthBar(true)
               .WithMinimap(true)
               .WithObjectives(true)
               .WithAmmoCounter(true)
               .WithTheme("tactical")
               .Activate();

            // Zobrazení briefingu
            Hud.DisplayMissionBriefing(
                $"Mise #{missionId}",
                "Dokončete všechny cíle mise."
            );

            Console.WriteLine(new string('=', 50));
            Console.WriteLine("  MISE ÚSPĚŠNĚ SPUŠTĚNA!");
            Console.WriteLine(new string('=', 50) + "\n");

            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nKRITICKÁ CHYBA při spouštění mise: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Rychlé spuštění mise s výchozími hodnotami.
    /// </summary>
    public bool QuickLaunch(int missionId)
    {
        return LaunchMission(missionId, $"mission_{missionId}.map", "Hráč", "Voják");
    }
}
