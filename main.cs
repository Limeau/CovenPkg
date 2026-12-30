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
    public static string CovenColor = "#9933ff";

    public static byte CollusionerFramed;

    public static Vector2 ConjuredLocation;
    public static NumberOptionItem ConjurerRange;

    public static NumberOptionItem JinxAbilityUses;
    public static float JinxAbilityUsesGame;
    
    public static bool MedusaKillMode = false;
    public static NumberOptionItem MedusaStoneDelay;
    public static NumberOptionItem MedusaStoneDuration;

    public override void Load()
    {
        Instance = this;
        Logger = BepInEx.Logging.Logger.CreateLogSource("CovenPkg");
        
        /* ---------- Roles ---------- */
        
        var collusioner = new CustomRoles("Limeau.Collusioner", "Collusioner", "Frame others for your actions", "When the Collusioner kills a player, the target's real killer will be shown as a random non-Coven member.\n\nWith the Necronomicon, you may select who to frame via the Shapeshift menu.", CovenColor, RoleTypes.Shapeshifter, RoleCategories.CovenTrickery);
        collusioner.AddOnMurder((UnityAction<PlayerControl, PlayerControl>)((PlayerControl killer, PlayerControl target) =>
        {
            _ = new LateTask(() => { Main.RealKillers[target.PlayerId] = CollusionerFramed; }, 1f, "Collusion");
        }), isKiller: true);
        collusioner.AddOnShapeshift((UnityAction<PlayerControl, PlayerControl>)((PlayerControl shifter, PlayerControl target) =>
        {
            if (CovenManager.NecronomiconHolder == shifter.PlayerId) CollusionerFramed = target.PlayerId;
        }), isTarget: true, allow: false);
        collusioner.AddOnGameStart((UnityAction<PlayerControl>)((PlayerControl player) =>
        {
            if (!PlayerControl.AllPlayerControls.ToArray().Any(x => !x.IsPlayerCoven())) CollusionerFramed = player.PlayerId;
            CollusionerFramed = PlayerControl.AllPlayerControls.ToArray().Where(x => !x.IsPlayerCoven()).ToArray().RandomElement().PlayerId;
        }));
        
        var conjurer = new CustomRoles("Limeau.Conjurer", "Conjurer", "Conjure bombs remotely", "The Conjurer can use the Vanish button to mark a place to explode. Then, using the kill button, they can explode that place remotely.\n\nWith the Necronomicon, the Conjurer also kills their kill target.", CovenColor, RoleTypes.Phantom, RoleCategories.CovenKilling);
        ConjurerRange = new NumberOptionItem("Limeau.Conjurer.BombRange", "Explosion Radius", OptionTabs.RoleSetting, 1f, 0.25f, 2f, 0.25f,  suffix: NumberOptionSuffixes.Multiplier);
        conjurer.SetupAdvancedNumberOption(ConjurerRange);
        conjurer.AddOnGameStart((UnityAction<PlayerControl>)((PlayerControl player) =>
        {
            ConjuredLocation = new Vector2(0, 0);
        }));
        conjurer.AddOnVanish((UnityAction<PlayerControl>)((PlayerControl player) =>
        {
            ConjuredLocation = new Vector2(0, 0);
        }), isTarget: true, allow: false);
        conjurer.AddOnMurder((UnityAction<PlayerControl, PlayerControl>)((PlayerControl killer, PlayerControl target) =>
        {
            foreach (var player in PlayerControl.AllPlayerControls.ToArray().Where(x => !x.Data.IsDead))
            {
                if (Vector2.Distance(ConjuredLocation, player.transform.position) <= ConjurerRange.Value)
                {
                    player.MurderPlayer(player);
                    Main.RealKillers[player.PlayerId] = killer.PlayerId;
                }
            }
            if (CovenManager.NecronomiconHolder == killer.PlayerId)
            {
                killer.MurderPlayer(target);
            }
            killer.ResetKillCooldown();
        }), isKiller: true, allow: false);
        
        var jinx = new CustomRoles("Limeau.Jinx", "Jinx", "Reject kills from your threats", "When someone attempts to kill the Jinx, they will not be killed and will kill their killer. However, the Jinx can only do this so many times.\n\nWith the Necronomicon, the Jinx's kill cooldown will be set to 0 after being attacked.", CovenColor, RoleTypes.Impostor, RoleCategories.CovenPower);
        JinxAbilityUses = new NumberOptionItem("Limeau.Jinx.AbilityUses", "Ability Uses", OptionTabs.RoleSetting, 2, 1, 4, 1);
        jinx.SetupAdvancedNumberOption(JinxAbilityUses);
        jinx.AddOnGameStart((UnityAction<PlayerControl>)((PlayerControl player) =>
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

        var medusa = new CustomRoles("Limeau.Medusa", "Medusa", "Stone players!",
            "The Medusa can use their kill button to either kill a player, or stone a player (freezing them in place). A player remains stoned until a meeting. Use the Vanish button to switch between modes.\n\nWith the Necronomicon, bodies killed by the Medusa will be unreportable.",
            CovenColor, RoleTypes.Phantom, RoleCategories.CovenUtility);

        MedusaStoneDelay = new NumberOptionItem("Limeau.Medusa.StoneDelay", "Stone Delay", OptionTabs.RoleSetting, 5, 1, 15, 1, suffix: NumberOptionSuffixes.Seconds);
        MedusaStoneDuration = new NumberOptionItem("Limeau.Medusa.AbilityUses", "Stone Duration", OptionTabs.RoleSetting, 10, 5, 20, 1, suffix: NumberOptionSuffixes.Seconds);
        medusa.SetupAdvancedNumberOption(MedusaStoneDelay);
        medusa.SetupAdvancedNumberOption(MedusaStoneDuration);
        medusa.AddOnGameStart((UnityAction<PlayerControl>)((PlayerControl player) =>
        {
            MedusaKillMode = false;
        }));
        medusa.AddOnVanish((UnityAction<PlayerControl>)((PlayerControl player) =>
        {
            MedusaKillMode = !MedusaKillMode;
            if (MedusaKillMode) player.NameNotify("Switched to Kill Mode", 2f);
            else player.NameNotify("Switched to Stone Mode", 2f);
        }), isTarget: true, allow: false);
        medusa.AddOnMurder((UnityAction<PlayerControl, PlayerControl>)((PlayerControl killer, PlayerControl target) =>
        {
            if (MedusaKillMode)
            {
                killer.MurderPlayer(target);
                killer.ResetKillCooldown();
                if (CovenManager.NecronomiconHolder == killer.PlayerId)
                    PlayerControlPatch.UnreportableBodies.Add(target.PlayerId);
            }
            else
                _ = new LateTask(() =>
                {
                    var tmpSpeed = CustomGameOptionsManager.PlayerOptions[target]
                        .GetFloat(FloatOptionNames.PlayerSpeedMod);
                    target.SetSpeed(0);
                    _ = new LateTask(() =>
                    {
                        target.SetSpeed(tmpSpeed);
                    }, MedusaStoneDuration.Value, "Remove Stone");
                }, MedusaStoneDelay.Value, "Add Stone");

        }), isKiller: true, allow: false);
        
        var necromancer = new CustomRoles("Limeau.Necromancer", "Necromancer", "Hand off the Necronomicon", "If the Necromancer has the necronomicon when they die, they can hand it off to another Coven member using their protect button.", CovenColor, RoleTypes.GuardianAngel, RoleCategories.CovenGhosts);
        necromancer.AddOnProtect((UnityAction<PlayerControl, PlayerControl>)((PlayerControl angel, PlayerControl target) =>
        {
            if (CovenManager.NecronomiconHolder == angel.PlayerId)
            {
                angel.RemoveModifier(CovenManager.Necronomicon);
                target.AddModifier(CovenManager.Necronomicon);
                CovenManager.NecronomiconHolder = target.PlayerId;
            }

        }), isKiller: true, allow: false);
        
        collusioner.SetupCustomOption();
        conjurer.SetupCustomOption();
        jinx.SetupCustomOption();
        medusa.SetupCustomOption();
        necromancer.SetupCustomOption();

        Main.AllRoles.Remove("Collusioner");
        Main.AllRoles.Add("Collusioner", collusioner);
        Main.AllRoles.Remove("Conjurer");
        Main.AllRoles.Add("Conjurer", conjurer);
        Main.AllRoles.Remove("Jinx");
        Main.AllRoles.Add("Jinx", jinx);
        Main.AllRoles.Remove("Medusa");
        Main.AllRoles.Add("Medusa", medusa);
        Main.AllRoles.Remove("Necromancer");
        Main.AllRoles.Add("Necromancer", necromancer);
        
    }
}