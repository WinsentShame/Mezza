namespace Mezza.Entity;

public sealed unsafe class HurtResistantTime : MSDK
{
    public HurtResistantTime() : base("pk", "Z", "I")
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
}
