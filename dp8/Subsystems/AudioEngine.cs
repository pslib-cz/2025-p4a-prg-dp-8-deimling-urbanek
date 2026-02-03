namespace dp8.Subsystems;

/// <summary>
/// Subsystém pro zvukové efekty.
/// Vytvořen studentem D - používá async vzor a callback.
/// </summary>
public class AudioEngine
{
    private bool _isInitialized = false;
    private float _masterVolume = 1.0f;

    /// <summary>
    /// Callback volaný po dokončení inicializace.
    /// </summary>
    public Action<bool>? OnInitComplete { get; set; }

    /// <summary>
    /// Inicializuje audio engine.
    /// </summary>
    /// <param name="volume">Hlasitost 0.0 - 1.0</param>
    /// <param name="enableSurround">Povolit prostorový zvuk</param>
    public void Initialize(float volume = 0.8f, bool enableSurround = true)
    {
        Console.WriteLine($"[AudioEngine] Spouštím audio engine (hlasitost: {volume * 100}%)...");
        
        _masterVolume = volume;
        
        // Simulace inicializace
        Thread.Sleep(50);
        
        _isInitialized = true;
        
        string surroundStatus = enableSurround ? "zapnutý" : "vypnutý";
        Console.WriteLine($"[AudioEngine] Audio engine připraven. Prostorový zvuk: {surroundStatus}");
        
        // Zavolání callbacku
        OnInitComplete?.Invoke(true);
    }

    /// <summary>
    /// Načte a přehraje hudbu na pozadí mise.
    /// </summary>
    /// <param name="trackId">ID hudební stopy</param>
    public void StartMissionAmbience(string trackId)
    {
        if (!_isInitialized)
        {
            throw new InvalidOperationException("AudioEngine není inicializován!");
        }

        Console.WriteLine($"[AudioEngine] Přehrávám ambientní hudbu: {trackId}");
    }

    /// <summary>
    /// Přehraje zvukový efekt.
    /// </summary>
    public void PlaySFX(string effectName)
    {
        Console.WriteLine($"[AudioEngine] SFX: {effectName}");
    }

    /// <summary>
    /// Nastaví hlasitost.
    /// </summary>
    public void SetVolume(float volume) => _masterVolume = Math.Clamp(volume, 0f, 1f);
}
