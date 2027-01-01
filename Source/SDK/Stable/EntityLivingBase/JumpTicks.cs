namespace Mezza.EntityLivingBase;

public sealed unsafe class JumpTicks : MSDK
{
    public JumpTicks() : base("pr", "bn", "I")
    {
    }

    public int Get(JObject* entity)
    {
        if (Jni.env == null || entity == null)
            return 0;

        ref JniEnv env = ref *Jni.env;

        if (!Init(ref env))
            return 0;

        return env.GetIntField(entity, field);
    }

    public void Set(JObject* entity, int value)
    {
        if (Jni.env == null || entity == null)
            return;

        ref JniEnv env = ref *Jni.env;

        if (!Init(ref env))
            return;

        env.SetIntField(entity, field, value);
    }
}
