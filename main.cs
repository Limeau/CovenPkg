using BepInEx;
using HarmonyLib;
using UnityEngine;
using AmongUs.GameOptions;
using BepInEx.Configuration;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using BepInEx.Unity.IL2CPP.Utils.Collections;
using InnerNet;
using Unity.Services.Analytics.Internal;

namespace CrewLocker;

[BepInPlugin("com.Limeau.CrewLocker", "CrewLocker", "1.0.0")]
[BepInProcess("Among Us.exe")]
public class Locker : BasePlugin
{
    public static Locker Instance;
    public static ManualLogSource Logger;
    public Dispatcher dispatcher;
    public Harmony harmony = new Harmony("com.Limeau.CrewLocker");
        
    public override void Load()
    {
        Instance = this;
        Logger = BepInEx.Logging.Logger.CreateLogSource("CrewLocker");
        harmony.PatchAll();

        ConsoleManager.DetachConsole();
        Logger.LogInfo("========= CrewLocker loaded! =========");
    }
}
