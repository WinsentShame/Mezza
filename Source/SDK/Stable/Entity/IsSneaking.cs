using Mezza.Minecraft;

namespace Mezza.Entity;

public sealed unsafe class IsSneaking : MSDK
{
    public IsSneaking() : base("pk", "av", "()Z")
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
