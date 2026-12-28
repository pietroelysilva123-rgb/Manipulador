using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;

namespace Manipulador;

[BepInPlugin("com.manipulador.mod", "Manipulador", "0.1.0")]
[BepInProcess("Among Us.exe")]
public class ManipuladorPlugin : BasePlugin
{
    public static ManipuladorPlugin Instance;

    public override void Load()
    {
        Instance = this;
        new Harmony("com.manipulador.mod").PatchAll();
        Log.LogInfo("Manipulador carregado!");
    }
}

// Avisa no console quando a partida abre
[HarmonyPatch(typeof(HudManager), nameof(HudManager.Start))]
public static class AvisoPatch
{
    public static void Postfix()
    {
        ManipuladorPlugin.Instance.Log.LogInfo("Manipulador na partida!");
    }
}
