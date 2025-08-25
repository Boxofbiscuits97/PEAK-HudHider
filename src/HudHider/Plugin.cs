using BepInEx;
using BepInEx.Logging;
using BepInEx.Configuration;
using UnityEngine;

namespace HudHider;

[BepInAutoPlugin]
public partial class Plugin : BaseUnityPlugin
{
    internal static ManualLogSource Log { get; private set; } = null!;
    internal static MyModConfig BoundConfig { get; private set; } = null!; 
    private GameObject? Hud;
    private GameObject? Names;

    private void Awake()
    {
        Log = Logger;
        Log.LogInfo($"Plugin {Name} is loaded!");

        BoundConfig = new MyModConfig(base.Config);
    }

    private void Update()
    {
        if (Hud == null) Hud = GameObject.Find("Canvas_HUD");
        if (Names == null) Names = GameObject.Find("Canvas_Names");

        if (Input.GetKeyDown(BoundConfig.hudBinding.Value))
        {
            if (Hud) Hud.SetActive(!Hud.activeSelf);
            if (Names) Names.SetActive(!Names.activeSelf);
        }
    }
}

public class MyModConfig
{
    public readonly ConfigEntry<KeyCode> hudBinding;

    public MyModConfig(ConfigFile cfg)
    {
        hudBinding = cfg.Bind(
            "Keybinds",
            "Toggle Hud",
            KeyCode.F1,
            "The key for toggling the Hud."
        );
    }
}