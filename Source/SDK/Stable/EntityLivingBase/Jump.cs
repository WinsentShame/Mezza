namespace Mezza.EntityLivingBase;

public sealed unsafe class Jump : MSDK
{
    public Jump() : base("pr", "bF", "()V")
    {
    }

    public void Call(JObject* entity)
    {
        if (Jni.env == null || entity == null)
            return;

        ref JniEnv env = ref *Jni.env;

        if (!Init(ref env))
            return;

        env.CallVoidMethod(entity, method);
    }
}
