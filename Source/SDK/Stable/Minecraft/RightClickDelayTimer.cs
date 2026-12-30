namespace Mezza.Minecraft;

public sealed unsafe class RightClickDelayTimer : MSDK
{
    private static readonly GetMinecraft get_minecraft = new GetMinecraft();

    public RightClickDelayTimer() : base("ave", "ap", "I")
    {
    }

    public void Set(int value)
    {
        if (Jni.env == null)
            return;

        ref JniEnv env = ref *Jni.env;

        if (!Init(ref env))
            return;

        JObject* minecraft = get_minecraft.Current;

        if (minecraft == null)
            return;

        env.SetIntField(minecraft, field, value);
    }
}
