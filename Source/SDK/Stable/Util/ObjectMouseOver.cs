using Mezza.Minecraft;

namespace Mezza.Util;

public sealed unsafe class ObjectMouseOver : MSDK
{
    private static readonly GetMinecraft get_minecraft = new GetMinecraft();

    public ObjectMouseOver() : base("ave", "s", "Lauh;")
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
