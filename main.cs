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
using UnityEngine.Events;

namespace TesterRole;

[BepInPlugin("com.Limeau.CovenPkg", "CovenPkg", "1.0.0")]
[BepInDependency("com.Limeau.TownofHostOptimized")]
[BepInProcess("Among Us.exe")]
public class Role : BasePlugin
{
    public static ManualLogSource Logger;
    public Harmony harmony = new("com.Limeau.CovenPkg");
    public static Role Instance;

    public static NumberOptionItem JinxAbilityUses;
    public static float JinxAbilityUsesGame;
    public override void Load()
    {
        Instance = this;
        Logger = BepInEx.Logging.Logger.CreateLogSource("CovenPkg");
        var jinx = new CustomRoles("Limeau.Jinx", "Jinx", "Reject kills from your threats", "When someone attempts to kill the Jinx, they will not be killed and will kill their killer. However, the Jinx can only do this so many times.\n\nWith the Necronomicon, the Jinx's kill cooldown will be set to 0 after being attacked.", "#9933ff", RoleTypes.Impostor, RoleCategories.CovenPower);
        JinxAbilityUses = new NumberOptionItem("Limeau.Jinx.AbilityUses", "Ability Uses", OptionTabs.RoleSetting, 2, 1, 4, 1);
        jinx.SetupAdvancedNumberOption(JinxAbilityUses);
        jinx.SetupCustomOption();
        jinx.AddOnGameStart((UnityAction<PlayerControl>)((PlayerControl killer) =>
        {
            JinxAbilityUsesGame = JinxAbilityUses.Value;
        }));
        jinx.AddOnMurder((UnityAction<PlayerControl, PlayerControl>)((PlayerControl killer, PlayerControl target) =>
        {
            if (JinxAbilityUsesGame < 1)
            {
                killer.MurderPlayer(target);
                killer.ResetKillCooldown();
            }
            else
            {
                JinxAbilityUsesGame -= 1;
                target.MurderPlayer(killer);
                if (CovenManager.NecronomiconHolder == target.PlayerId)
                {
                    target.SetKillTimer(0);
                    target.RpcGuardAndKill();
                }
                else target.ResetKillCooldown();
            }
        }), isTarget: true, allow: false);
        Main.AllRoles.Remove("Jinx");
        Main.AllRoles.Add("Jinx", jinx);
    }
}
