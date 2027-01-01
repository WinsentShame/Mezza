namespace Mezza.Util;

public static unsafe class MovingObjectPosition
{
    private static JClass* clazz;
    private static JFieldID* entity_hit_field;

    private static bool Init(ref JniEnv env)
    {
        if (clazz != null)
            return true;

        JClass* cls = ClassLoader.FindClass("auh");

        if (cls == null)
            return false;

        JFieldID* field_id = env.GetFieldID(cls, "d", "Lpk;");

        if (field_id == null)
        {
            env.ExceptionClear();
            return false;
        }

        entity_hit_field = field_id;
        clazz = cls;
        return true;
    }

    public static JObject* GetEntityHit(JObject* mop)
    {
        if (Jni.env == null || mop == null)
            return null;

        ref JniEnv env = ref *Jni.env;

        if (!Init(ref env))
            return null;

        return env.GetObjectField(mop, entity_hit_field);
    }
}
