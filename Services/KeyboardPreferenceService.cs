using Microsoft.JSInterop;

namespace Kontor.Services;

/// <summary>
/// Per-circuit on/off switch for the MudKeyboard docked on-screen keyboard (see
/// MainLayout.razor and Components/Pages/Settings.razor). Persisted client-side
/// in localStorage so the preference survives across visits from the same browser.
/// </summary>
public class KeyboardPreferenceService(IJSRuntime jsRuntime)
{
    private const string StorageKey = "blazorServerApp.onScreenKeyboardEnabled";

    public bool Enabled { get; private set; } = true;

    private bool _initialized;

    public event Action? OnChange;

    public async Task InitializeAsync()
    {
        if (_initialized)
        {
            return;
        }
        _initialized = true;

        try
        {
            var stored = await jsRuntime.InvokeAsync<string?>("localStorage.getItem", StorageKey);
            if (bool.TryParse(stored, out var enabled) && enabled != Enabled)
            {
                Enabled = enabled;
                OnChange?.Invoke();
            }
        }
        catch (JSException)
        {
            // localStorage unavailable (e.g. pre-render) — keep the default.
        }
    }

    public async Task SetEnabledAsync(bool enabled)
    {
        if (Enabled == enabled)
        {
            return;
        }

        Enabled = enabled;
        OnChange?.Invoke();

        await jsRuntime.InvokeVoidAsync("localStorage.setItem", StorageKey, enabled.ToString());
    }
}
