using Mezza.Minecraft;
using MinecraftGameSettings = Mezza.Minecraft.GameSettings;

namespace Mezza.GameSettings;

public sealed unsafe class KeyBindSprint : MSDK
{
    private static readonly MinecraftGameSettings game_settings = new MinecraftGameSettings();

    public KeyBindSprint() : base("avh", "ae", "Lavb;")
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
