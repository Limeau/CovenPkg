using CrewLocker;
using HarmonyLib;
using Innersloth.Assets;
using PowerTools;
using UnityEngine;

[HarmonyPatch(typeof(HatManager), nameof(HatManager.Initialize))]
public static class HatPatch
{
    
    [HarmonyPostfix]
    public static void Postfix(HatManager __instance)
    {
        var hat = Create("TestHatCute", "Cute Test :3", 585, shouldUseSingle: true);
        var hats = __instance.allHats.ToList();
        if (!hats.Any(x => x.ProductId == hat.ProductId))
            hats.Add(hat);
        __instance.allHats = hats.ToArray();
    }
    public static HatData Create(string name, string displayName, int order, bool inFront = false, bool noBounce = false, bool matchPlayerColor = false, bool shouldUseSingle = false)
    {
        var hatData = ScriptableObject.CreateInstance<HatData>();
        hatData.InFront = inFront; 
        hatData.displayOrder = order;
        hatData.NoBounce = noBounce;
        hatData.ProductId = "locker_hat_" + name;
        hatData.StoreName = displayName;
        hatData.Free = true;
        var hatViewData = ScriptableObject.CreateInstance<HatViewData>();
        hatViewData.MainImage = SpriteLoader.LoadSprite("Hats.MainImage." + name + ".png");
        if (shouldUseSingle)
        { 
            hatViewData.BackImage = hatViewData.MainImage; 
            hatViewData.LeftMainImage = hatViewData.MainImage; 
            hatViewData.LeftBackImage = hatViewData.MainImage;
            hatViewData.ClimbImage = hatViewData.MainImage;
            hatViewData.FloorImage = hatViewData.MainImage;
            hatViewData.LeftClimbImage = hatViewData.MainImage;
            hatViewData.LeftFloorImage = hatViewData.MainImage;
        }
        else
        { 
            hatViewData.BackImage = SpriteLoader.LoadSprite("Hats.BackImage." + name + ".png");
            hatViewData.LeftMainImage = SpriteLoader.LoadSprite("Hats.LeftMainImage." + name + ".png");
            hatViewData.LeftBackImage = SpriteLoader.LoadSprite("Hats.LeftBackImage." + name + ".png");
            hatViewData.ClimbImage = SpriteLoader.LoadSprite("Hats.ClimbImage." + name + ".png");
            hatViewData.FloorImage = SpriteLoader.LoadSprite("Hats.FloorImage." + name + ".png");
            hatViewData.LeftClimbImage = SpriteLoader.LoadSprite("Hats.LeftClimbImage." + name + ".png"); 
            hatViewData.LeftFloorImage = SpriteLoader.LoadSprite("Hats.LeftFloorImage." + name + ".png");
        }
        CustomHatViews.Register(hatData, hatViewData);
        hatViewData.MatchPlayerColor = matchPlayerColor;
        return hatData;
    }
}
public static class CustomHatViews
{
    private static readonly Dictionary<string, HatViewData> Views = [];
    public static void Register(HatData hat, HatViewData viewData)
    {
        Views[hat.ProductId] = viewData;
    }
    public static bool TryGet(HatData hat, out HatViewData viewData)
    {
        return Views.TryGetValue(hat.ProductId, out viewData);
    }
}
[HarmonyPatch(typeof(HatData), nameof(HatData.CoLoadIcon))]
public static class HatDataCoLoadIconPatch
{
    [HarmonyPrefix]
    public static bool Prefix(HatData __instance, Action<Sprite, AddressableAsset> onLoaded)
    {
        if (!CustomHatViews.TryGet(__instance, out var viewData))
            return true;

        onLoaded?.Invoke(viewData.MainImage, null);
        return false;
    }
}
[HarmonyPatch(typeof(CosmeticData), nameof(CosmeticData.SetPreview))]
public static class CustomHatPreviewPatch
{
    [HarmonyPrefix]
    public static bool Prefix(CosmeticData __instance, SpriteRenderer renderer, int color)
    {
        if (__instance is not HatData hat || !CustomHatViews.TryGet(hat, out var viewData)) return true;
        if (renderer == null) return false;
        renderer.sprite = viewData.MainImage;
        if (!hat.PreviewCrewmateColor) renderer.sharedMaterial = DestroyableSingleton<HatManager>.Instance.DefaultShader;
        else
        {
            renderer.sharedMaterial = new Material(DestroyableSingleton<HatManager>.Instance.PlayerMaterial);
            PlayerMaterial.SetColors(color, renderer);
        }
        return false;
    }
}
[HarmonyPatch(typeof(CosmeticData), nameof(CosmeticData.GetItemName))]
public static class CustomCosmeticNamePatch
{
    [HarmonyPrefix]
    public static bool Prefix(CosmeticData __instance, ref string __result)
    {
        if (__instance is not HatData hat || !CustomHatViews.TryGet(hat, out _)) return true;
        __result = hat.StoreName;
        return false;
    }
}
[HarmonyPatch(typeof(HatParent), "SetHat", new[] { typeof(int) })]
public static class HatParentSetHatPatch
{
    [HarmonyPrefix]
    private static bool Prefix(HatParent __instance, int color)
    {
        
        var hat = __instance.Hat;
        if (hat == null || !CustomHatViews.TryGet(hat, out var viewData)) return true;
        __instance.SetMaterialColor(color);
        __instance.UnloadAsset();
        var spriteSyncNode =
            __instance.SpriteSyncNode ??
            __instance.GetComponent<SpriteAnimNodeSync>();
        if (spriteSyncNode != null)
            spriteSyncNode.NodeId = hat.NoBounce ? 1 : 0;
        if (hat.InFront)
        {
            __instance.BackLayer.enabled = false;
            __instance.FrontLayer.enabled = true;
            __instance.FrontLayer.sprite = viewData.MainImage;
        }
        else if (viewData.BackImage != null)
        {
            __instance.BackLayer.enabled = true;
            __instance.FrontLayer.enabled = true;
            __instance.BackLayer.sprite = viewData.BackImage;
            __instance.FrontLayer.sprite = viewData.MainImage;
        }
        else
        {
            __instance.BackLayer.enabled = true;
            __instance.FrontLayer.enabled = false;
            __instance.FrontLayer.sprite = null;
            __instance.BackLayer.sprite = viewData.MainImage;
        }
        if (__instance.options.Initialized && __instance.HideHat())
        {
            __instance.FrontLayer.enabled = false;
            __instance.BackLayer.enabled = false;
        }
        return false;
    }
}