using HarmonyLib;

public static class ManipuladorState
{
    public static bool Ativo;
}

[HarmonyPatch(typeof(ChatController), nameof(ChatController.SendChat))]
public static class ComandoManipulador
{
    static bool Prefix(ChatController __instance)
    {
        var txt = __instance.freeChatField.textArea.text.Trim().ToLower();
        if (txt != "/manipulador on" && txt != "/manipulador off")
            return true;

        ManipuladorState.Ativo = txt.EndsWith(" on");
        __instance.freeChatField.textArea.Clear();
        __instance.AddChatWarning(ManipuladorState.Ativo ? "Manipulador ligado" : "Manipulador desligado");
        return false; // não envia o comando no chat
    }
}
