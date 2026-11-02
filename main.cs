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

[BepInPlugin("com.Limeau.ClassicPkg", "ClassicPkg", "1.0.0")]
[BepInDependency("com.Limeau.TownofHostOptimized")]
[BepInProcess("Among Us.exe")]
public class Role : BasePlugin
{
    public static ManualLogSource Logger;
    public Harmony harmony = new("com.Limeau.ClassicPkg");
    public static Role Instance;
    public static CustomRoles Doctor;
    public static CustomRoles Sheriff;
    public static CustomRoles Eraser;
    public static CustomRoles Vampire;
    public static CustomRoles Jester;
    public static CustomRoles Vector;
    public static CustomRoles Bait;
    public static CustomRoles Guesser;
    public override void Load()
    {
        Instance = this;
        Logger = BepInEx.Logging.Logger.CreateLogSource("ClassicPkg");
        Doctor = new CustomRoles("Limeau.Doctor", "Doctor", "Find out what killed a player", "When a player dies, the Doctor is able to see what role killed said player. The role will appear above the player name.", "#25E8D8", RoleTypes.Scientist, RoleCategories.CrewmateSupport);
        //Doctor.SetupAdvancedBooleanOption(new BooleanOptionItem(".Test", "Test Bool", OptionTabs.RoleSetting, false));
        Doctor.SetupCustomOption();
    }
}
