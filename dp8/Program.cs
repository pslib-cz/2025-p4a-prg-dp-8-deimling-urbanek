using dp8;
using dp8.Subsystems;

Console.WriteLine("╔════════════════════════════════════════════════════════╗");
Console.WriteLine("║        DEMONSTRACE FACADE DESIGN PATTERN               ║");
Console.WriteLine("║              Herní Systém Misí                         ║");
Console.WriteLine("╚════════════════════════════════════════════════════════╝\n");

// ============================================================================
// UKÁZKA 1: Jednoduché spuštění mise pomocí fasády
// ============================================================================
Console.WriteLine("▶ UKÁZKA 1: Spuštění mise jedním příkazem (Facade)\n");

var game = new GameMissionFacade();
game.LaunchMission(
    missionId: 1,
    mapName: "desert_storm.map",
    playerName: "Commander",
    playerClass: "Speciální jednotky"
);

Console.WriteLine("\n" + new string('-', 60) + "\n");

// ============================================================================
// UKÁZKA 2: Rychlé spuštění mise
// ============================================================================
Console.WriteLine("▶ UKÁZKA 2: Rychlé spuštění mise (QuickLaunch)\n");

game.QuickLaunch(missionId: 2);

Console.WriteLine("\n" + new string('-', 60) + "\n");

// ============================================================================
// UKÁZKA 3: Pokročilé použití - přímý přístup k subsystémům
// ============================================================================
Console.WriteLine("▶ UKÁZKA 3: Pokročilé použití - přístup k jednotlivým subsystémům\n");

// Pokročilý uživatel může přistupovat k subsystémům přímo
Console.WriteLine("→ Přímo volám MapLoader...");
game.Map.LoadMapFromFile("custom_arena.map");
Console.WriteLine($"   Info: {game.Map.GetMapInfo()}");

Console.WriteLine("\n→ Přímo volám AudioEngine...");
game.Audio.PlaySFX("explosion_big");
game.Audio.SetVolume(0.5f);

Console.WriteLine("\n→ Přímo konfiguruji HUD...");
game.Hud
    .WithHealthBar(true)
    .WithMinimap(false)  // Vypneme minimapu pro hardcore mód
    .WithObjectives(true)
    .WithAmmoCounter(true)
    .WithTheme("minimalist")
    .Activate();

Console.WriteLine("\n" + new string('-', 60) + "\n");

// ============================================================================
// UKÁZKA 4: Zcela manuální použití bez fasády
// ============================================================================
Console.WriteLine("▶ UKÁZKA 4: Manuální vytvoření subsystémů bez fasády\n");

// Ukázka toho, jak složité by bylo spouštět misi bez fasády
var mapLoader = new MapLoader("custom/maps/");
var charManager = new CharacterManager(maxCharacters: 20);
var inventory = new InventorySystem();
var audio = new AudioEngine();
var hud = new HudController();

Console.WriteLine("Bez fasády musí programátor znát správné pořadí volání:\n");
mapLoader.LoadMapFromFile("bonus_level.map");
charManager.InitPlayer("TestPlayer", "Ranger");
charManager.SpawnNPCsForMission(99);
inventory.CheckAndPrepare(3);
inventory.AddDefaultMissionItems();
audio.Initialize(0.6f, false);
audio.StartMissionAmbience("bonus_music");
hud.WithHealthBar(true).WithMinimap(true).WithTheme("retro").Activate();

Console.WriteLine("\n" + new string('=', 60));
Console.WriteLine("  DEMONSTRACE DOKONČENA");
Console.WriteLine(new string('=', 60));
