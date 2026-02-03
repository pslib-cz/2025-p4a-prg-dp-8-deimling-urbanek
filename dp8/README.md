# Facade Design Pattern - Herní Systém Misí

## Popis problému

Ve školním herním projektu je potřeba spustit "herní misi", což vyžaduje aktivaci několika subsystémů. Každý subsystém má:
- Jiné názvy metod
- Různé parametry
- Odlišný způsob hlášení chyb

**Subsystémy:**
1. **MapLoader** - Načítání herní mapy
2. **CharacterManager** - Inicializace postav hráče a NPC
3. **InventorySystem** - Kontrola a příprava inventáře
4. **AudioEngine** - Zvukové efekty a hudba
5. **HudController** - Herní HUD (heads-up display)

## Řešení: Facade Pattern

Facade (Fasáda) poskytuje jednotné rozhraní k sadě rozhraní subsystému. Definuje rozhraní vyšší úrovně, které usnadňuje použití subsystému.

## Struktura projektu

```
dp8/
├── Subsystems/
│   ├── MapLoader.cs          # Načítání map (výjimky)
│   ├── CharacterManager.cs   # Správa postav
│   ├── InventorySystem.cs    # Inventář (chybové kódy)
│   ├── AudioEngine.cs        # Audio (callback vzor)
│   └── HudController.cs      # HUD (fluent interface)
├── GameMissionFacade.cs      # FASÁDA
└── Program.cs                # Demo
```

## Použití

### Jednoduché spuštění mise (fasáda)
```csharp
var game = new GameMissionFacade();
game.LaunchMission(1, "level1.map", "Hráč", "Voják");
// nebo
game.QuickLaunch(1);
```

### Pokročilé použití (přímý přístup k subsystémům)
```csharp
var game = new GameMissionFacade();

// Přímý přístup k jednotlivým subsystémům
game.Map.LoadMapFromFile("custom.map");
game.Audio.PlaySFX("boom");
game.Hud.WithMinimap(false).Activate();
```

## Výhody Facade patternu

1. **Zjednodušení** - Jeden příkaz místo složité sekvence
2. **Zapouzdření** - Skrývá komplexitu subsystémů
3. **Flexibilita** - Pokročilí uživatelé mají stále přístup k detailům
4. **Údržba** - Změny v subsystémech neovlivní klientský kód
