namespace Mezza.Entity;

public sealed unsafe class OnGround : MSDK
{
    public OnGround() : base("pk", "C", "Z")
    {
    }

    public bool Get(JObject* entity)
    {
        if (Jni.env == null || entity == null)
            return false;

        ref JniEnv env = ref *Jni.env;

        if (!Init(ref env))
            return false;

        return env.GetBooleanField(entity, field);
    }
}
