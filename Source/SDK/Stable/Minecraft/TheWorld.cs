namespace Mezza.Minecraft;

public sealed unsafe class TheWorld : MSDK
{
    private static readonly GetMinecraft get_minecraft = new GetMinecraft();

    public TheWorld() : base("ave", "f", "Lbdb;")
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
