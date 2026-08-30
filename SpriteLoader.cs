using System.Reflection;
using System.Resources;
using CrewLocker;
using UnityEngine;

namespace CrewLocker;

public class SpriteLoader
{
    public static Sprite LoadSprite(string path, float pixelsPerUnit = 200f)
    {
        try
        {
            Texture2D texture = LoadTextureFromResources("CrewLocker." + path);
            Sprite sprite = Sprite.Create(texture, new(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f), pixelsPerUnit);
            sprite.hideFlags |= HideFlags.HideAndDontSave | HideFlags.DontSaveInEditor;
            return sprite;
        }
        catch (Exception e)
        {
            Locker.Logger.LogInfo($"Failed to read Texture： {path}");
            Locker.Logger.LogInfo($"{e}");
        }

        return null;
    }

    public static Texture2D LoadTextureFromResources(string path)
    {
        try
        {
            var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(path);
            if (stream == null) throw new MissingManifestResourceException($"Resource not found: {path}");
            var texture = new Texture2D(1, 1, TextureFormat.ARGB32, false);
            using var ms = new MemoryStream();
            stream.CopyTo(ms);
            texture.LoadImage(ms.ToArray(), false);
            return texture;
        }
        catch (Exception e)
        {
            Locker.Logger.LogInfo($"Failed to read Texture： {path}");
            Locker.Logger.LogInfo($"{e}");
        }

        return null;
    }
}