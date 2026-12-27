
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using MiraAPI.PluginLoading;
using MiraAPI.Roles;
using Reactor;
using Reactor.Networking;
using Reactor.Networking.Attributes;
using UnityEngine;

namespace Manipulador;

[BepInAutoPlugin("krav.manipulador", "Manipulador")]
[BepInProcess("Among Us.exe")]
[BepInDependency(ReactorPlugin.Id)]
[BepInDependency(MiraApiPlugin.Id)]
[ReactorModFlags(ModFlags.RequireOnAllClients)]

public partial class ManipuladorPlugin : BasePlugin, IMiraPlugin
{
    public Harmony Harmony { get; } = new(Id);

    public ConfigFile GetConfigFile() => Config;

    public string OptionsTitleText => "Manipulador";

    public override void Load()
    {
        Harmony.PatchAll();
        Logger.Info("Manipulador carregado!");
    }
}

public class ManipuladorRole : ImpostorRole, ICustomRole
{
    public string RoleName => "Manipulador";

    public string RoleDescription =>
        "Engane os Detetives, confunda o Rastreador e crie ilusões.";

    public string RoleLongDescription =>
        "Um Impostor com três habilidades especiais.";

    public Color RoleColor => Color.magenta;

    public ModdedRoleTeams Team => ModdedRoleTeams.Impostor;

    public CustomRoleConfiguration Configuration =>
        new CustomRoleConfiguration(this)
        {
            MaxRoleCount = 1,
            DefaultRoleCount = 1,
            DefaultChance = 100
        };
}
