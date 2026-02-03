namespace dp8.Subsystems;

/// <summary>
/// Subsystém pro kontrolu a správu inventáře.
/// Vytvořen studentem C - vrací chybový kód místo výjimek.
/// </summary>
public class InventorySystem
{
    private Dictionary<string, int> _items = new();

    /// <summary>
    /// Kódy výsledků operací s inventářem.
    /// </summary>
    public enum InventoryResult
    {
        Success = 0,
        InventoryFull = 1,
        ItemNotFound = 2,
        InsufficientSpace = 3,
        InvalidItem = 4
    }

    /// <summary>
    /// Zkontroluje a připraví inventář pro misi.
    /// </summary>
    /// <param name="requiredSlots">Minimální počet volných slotů</param>
    /// <returns>Kód výsledku operace</returns>
    public InventoryResult CheckAndPrepare(int requiredSlots)
    {
        Console.WriteLine($"[InventorySystem] Kontroluji inventář (potřeba {requiredSlots} slotů)...");
        
        // Simulace kontroly
        int currentFreeSlots = 15;
        
        if (requiredSlots > currentFreeSlots)
        {
            Console.WriteLine("[InventorySystem] CHYBA: Nedostatek místa v inventáři!");
            return InventoryResult.InsufficientSpace;
        }

        Console.WriteLine($"[InventorySystem] Inventář OK. Volných slotů: {currentFreeSlots}");
        return InventoryResult.Success;
    }

    /// <summary>
    /// Přidá výchozí vybavení pro misi.
    /// </summary>
    public InventoryResult AddDefaultMissionItems()
    {
        Console.WriteLine("[InventorySystem] Přidávám výchozí vybavení mise...");
        
        _items["Lékárnička"] = 3;
        _items["Munice"] = 100;
        _items["Mapa"] = 1;
        
        Console.WriteLine("[InventorySystem] Přidány: Lékárnička x3, Munice x100, Mapa x1");
        return InventoryResult.Success;
    }

    /// <summary>
    /// Vrátí obsah inventáře.
    /// </summary>
    public Dictionary<string, int> GetInventoryContents() => new(_items);
}
