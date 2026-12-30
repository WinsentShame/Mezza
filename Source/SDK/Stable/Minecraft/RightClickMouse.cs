namespace Mezza.Minecraft;

public sealed unsafe class RightClickMouse : MSDK
{
    private static readonly GetMinecraft get_minecraft = new GetMinecraft();

    public RightClickMouse() : base("ave", "ax", "()V")
    {
    }

    public void Call()
    {
        if (Jni.env == null)
            return;

        ref JniEnv env = ref *Jni.env;

        if (!Init(ref env))
            return;

        JObject* minecraft = get_minecraft.Current;

        if (minecraft == null)
            return;

        env.CallVoidMethod(minecraft, method);
    }
}
