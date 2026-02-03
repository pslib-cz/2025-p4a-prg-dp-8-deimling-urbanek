namespace dp8.Subsystems;

/// <summary>
/// Subsystém pro herní HUD (Heads-Up Display).
/// Vytvořen studentem E - používá fluent interface vzor.
/// </summary>
public class HudController
{
    private bool _showHealthBar = true;
    private bool _showMinimap = true;
    private bool _showObjectives = true;
    private bool _showAmmo = true;
    private string _currentTheme = "default";

    /// <summary>
    /// Nastaví viditelnost ukazatele zdraví.
    /// </summary>
    public HudController WithHealthBar(bool show)
    {
        _showHealthBar = show;
        return this;
    }

    /// <summary>
    /// Nastaví viditelnost minimapy.
    /// </summary>
    public HudController WithMinimap(bool show)
    {
        _showMinimap = show;
        return this;
    }

    /// <summary>
    /// Nastaví viditelnost úkolů mise.
    /// </summary>
    public HudController WithObjectives(bool show)
    {
        _showObjectives = show;
        return this;
    }

    /// <summary>
    /// Nastaví viditelnost počítadla munice.
    /// </summary>
    public HudController WithAmmoCounter(bool show)
    {
        _showAmmo = show;
        return this;
    }

    /// <summary>
    /// Nastaví vizuální téma HUDu.
    /// </summary>
    public HudController WithTheme(string themeName)
    {
        _currentTheme = themeName;
        return this;
    }

    /// <summary>
    /// Aktivuje HUD s nakonfigurovaným nastavením.
    /// </summary>
    public void Activate()
    {
        Console.WriteLine("[HudController] Aktivuji herní HUD...");
        Console.WriteLine($"[HudController] Téma: {_currentTheme}");
        Console.WriteLine($"[HudController] Zdraví: {(_showHealthBar ? "ANO" : "NE")} | " +
                         $"Minimapa: {(_showMinimap ? "ANO" : "NE")} | " +
                         $"Úkoly: {(_showObjectives ? "ANO" : "NE")} | " +
                         $"Munice: {(_showAmmo ? "ANO" : "NE")}");
        Console.WriteLine("[HudController] HUD aktivován.");
    }

    /// <summary>
    /// Zobrazí uvítací zprávu mise.
    /// </summary>
    public void DisplayMissionBriefing(string missionName, string description)
    {
        Console.WriteLine($"\n╔══════════════════════════════════════╗");
        Console.WriteLine($"║  MISE: {missionName,-28} ║");
        Console.WriteLine($"╠══════════════════════════════════════╣");
        Console.WriteLine($"║  {description,-36} ║");
        Console.WriteLine($"╚══════════════════════════════════════╝\n");
    }
}
