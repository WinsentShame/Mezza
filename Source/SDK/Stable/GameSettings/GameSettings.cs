using Mezza.Minecraft;

namespace Mezza.GameSettings;

public sealed unsafe class GameSettings : MSDK
{
    private static readonly GetMinecraft get_minecraft = new GetMinecraft();

    public GameSettings() : base("ave", "t", "Lavh;")
    {
    }

    protected override JObject* Read(ref JniEnv env)
    {
        JObject* minecraft = get_minecraft.Current;

        if (minecraft == null)
            return null;

        return env.GetObjectField(minecraft, field);
    }
}
