using AmongUs.GameOptions;
using HarmonyLib;
using UnityEngine;

// Te coloca de impostor (só funciona se você for o host)
[HarmonyPatch(typeof(RoleManager), nameof(RoleManager.SelectRoles))]
public static class VirarImpostor
{
    static void Postfix()
    {
        if (ManipuladorState.Ativo && AmongUsClient.Instance.AmHost)
            PlayerControl.LocalPlayer.RpcSetRole(RoleTypes.Impostor, true);
    }
}

// Cria os três botões
[HarmonyPatch(typeof(HudManager), nameof(HudManager.Update))]
public static class Botoes
{
    static ActionButton enganar, clone, ilusao;

    static void Postfix(HudManager __instance)
    {
        var eu = PlayerControl.LocalPlayer;
        bool mostrar = ManipuladorState.Ativo && ShipStatus.Instance != null
            && eu != null && eu.Data != null && eu.Data.Role != null
            && eu.Data.Role.IsImpostor && !eu.Data.IsDead
            && MeetingHud.Instance == null;

        if (mostrar && enganar == null)
        {
            enganar = Criar(__instance, "Enganar");
            clone = Criar(__instance, "Clone");
            ilusao = Criar(__instance, "Ilusão");
        }

        foreach (var b in new[] { enganar, clone, ilusao })
            if (b != null) b.gameObject.SetActive(mostrar);
    }

    static ActionButton Criar(HudManager hud, string nome)
    {
        ActionButton b = Object.Instantiate(hud.KillButton, hud.KillButton.transform.parent);
        b.OverrideText(nome);
        b.SetEnabled();
        b.SetCoolDown(0f, 1f);
        var toque = b.GetComponent<PassiveButton>();
        toque.OnClick = new UnityEngine.UI.Button.ButtonClickedEvent();
        toque.OnClick.AddListener((System.Action)(() =>
            hud.Chat.AddChatWarning(nome + ": ainda sem efeito")));
        return b;
    }
}
