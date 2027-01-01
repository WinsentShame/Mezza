namespace Mezza.Entity;

public sealed unsafe class FallDistance : MSDK
{
    public FallDistance() : base("pk", "O", "F")
    {
    }

    public float Get(JObject* entity)
    {
        if (Jni.env == null || entity == null)
            return 0;

        ref JniEnv env = ref *Jni.env;

        if (!Init(ref env))
            return 0;

        return env.GetFloatField(entity, field);
    }
}
