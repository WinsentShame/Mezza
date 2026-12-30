using Mezza.Minecraft;

namespace Mezza.EntityLivingBase;

public sealed unsafe class SwingItem : MSDK
{
    private static readonly ThePlayer the_player = new ThePlayer();

    public SwingItem() : base("pr", "bw", "()V")
    {
    }

    public void Call()
    {
        if (Jni.env == null)
            return;

        ref JniEnv env = ref *Jni.env;

        if (!Init(ref env))
            return;

        JObject* entity = the_player.Current;

        if (entity == null)
            return;

        env.CallVoidMethod(entity, method);
    }
}
