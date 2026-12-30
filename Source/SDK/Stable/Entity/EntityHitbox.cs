using Mezza.Minecraft;

namespace Mezza.Entity;

public sealed unsafe class EntityWidth : MSDK
{
    public EntityWidth() : base("pk", "J", "F")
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

public sealed unsafe class EntityHeight : MSDK
{
    public EntityHeight() : base("pk", "K", "F")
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

public sealed unsafe class EntityBoundingBox : MSDK
{
    public EntityBoundingBox() : base("pk", "f", "Laug;")
    {
    }

    public JObject* Get(JObject* entity)
    {
        if (Jni.env == null || entity == null)
            return null;

        ref JniEnv env = ref *Jni.env;

        if (!Init(ref env))
            return null;

        return env.GetObjectField(entity, field);
    }
}
