namespace Mezza.Minecraft;

public sealed unsafe class ThePlayer : MSDK
{
    private static readonly GetMinecraft get_minecraft = new GetMinecraft();

    public ThePlayer() : base("ave", "h", "Lbew;")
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
