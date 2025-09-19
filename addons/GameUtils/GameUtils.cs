using Godot;
using Godot.Collections;

namespace Game.Utils;

public static partial class GameUtils
{
    public static Vector2[] ParseVector2ArrayString(string input)
    {
        input = input.Trim('[', ']');

        var matches = MyRegex().Matches(input);

        var list = new System.Collections.Generic.List<Vector2>();
        foreach (System.Text.RegularExpressions.Match m in matches)
        {
            float x = float.Parse(m.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture);
            float y = float.Parse(m.Groups[2].Value, System.Globalization.CultureInfo.InvariantCulture);
            list.Add(new Vector2(x, y));
        }

        return [.. list];
    }

    public static Vector2 ParseVector2(string input)
    {
        return GD.StrToVar("Vector2" + input).As<Vector2>();
    }

    [System.Text.RegularExpressions.GeneratedRegex(@"\((-?\d+\.?\d*),\s*(-?\d+\.?\d*)\)")]
    private static partial System.Text.RegularExpressions.Regex MyRegex();

    public static Dictionary<string, SpriteFrames> LoadFromDictionary(Dictionary rawDict)
    {
        var typedSpriteFrames = new Dictionary<string, SpriteFrames>();

        foreach (var (k, v) in rawDict)
        {
            if (k.Obj is string key && v.Obj is string path)
            {
                var frames = ResourceLoader.Load<SpriteFrames>(path);
                if (frames != null)
                    typedSpriteFrames[key] = frames;
                else
                    GD.PrintErr($"Failed to load SpriteFrames at path: {path}");
            }
        }

        return typedSpriteFrames;
    }
}
