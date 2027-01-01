namespace Mezza.Entity;

public sealed unsafe class IsInWater : MSDK
{
    public IsInWater() : base("pk", "V", "()Z")
    {
    }

    public bool Get(JObject* entity)
    {
        if (Jni.env == null || entity == null)
            return false;

        ref JniEnv env = ref *Jni.env;

        if (!Init(ref env))
            return false;

        return env.CallBooleanMethod(entity, method);
    }
}
