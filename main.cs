using BepInEx;
using HarmonyLib;
using UnityEngine;
using AmongUs.GameOptions;
using BepInEx.Configuration;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using BepInEx.Unity.IL2CPP.Utils.Collections;
using InnerNet;
using TOHO;

namespace TesterRole;

[BepInPlugin("com.Limeau.TesterRole", "TesterRole", "1.0.0")]
[BepInDependency("com.Limeau.TownofHostOptimized")]
[BepInProcess("Among Us.exe")]
public class Role : BasePlugin
{
    public static ManualLogSource Logger;
    public Harmony harmony = new("com.Limeau.TesterRole");
    public static Role Instance;
    public static CustomRoles TesterRole;
    public override void Load()
    {
        Instance = this;
        Logger = BepInEx.Logging.Logger.CreateLogSource("TesterRole");
        TesterRole = new CustomRoles("Limeau.Tester", "Tester", "I'm a tester yippee!", "Yay! I am a tester! I test things, it's fun!", "#808080", RoleTypes.Crewmate, RoleCategories.CrewmateSupport);
        TesterRole.SetupAdvancedBooleanOption(new BooleanOptionItem(".Test", "Test Bool", OptionTabs.RoleSetting, false));
        TesterRole.SetupCustomOption();
    }
}
