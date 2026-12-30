
using Mezza.Minecraft;

namespace Mezza.GameSettings;

public sealed unsafe class KeyBindUseItem : MSDK
{
    private static readonly GameSettings game_settings = new GameSettings();

    public KeyBindUseItem() : base("avh", "ag", "Lavb;")
    {
    }

    protected override JObject* Read(ref JniEnv env)
    {
        JObject* settings = game_settings.Current;

        if (settings == null)
            return null;

        return env.GetObjectField(settings, field);
    }
}
