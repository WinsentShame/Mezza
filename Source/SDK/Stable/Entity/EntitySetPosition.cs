namespace Mezza.Entity;

public static unsafe class EntitySetPosition
{
    private static JClass* clazz;
    private static JMethodID* method;

    private static bool Init(ref JniEnv env)
    {
        if (clazz != null)
            return true;

        JClass* cls = ClassLoader.FindClass("pk");

        if (cls == null)
            return false;

        JMethodID* mid = env.GetMethodID(cls, "b", "(DDD)V");

        if (mid == null)
            return false;

        method = mid;
        clazz = cls;
        return true;
    }

    public static void Call(JObject* entity, double x, double y, double z)
    {
        if (Jni.env == null || entity == null)
            return;

        ref JniEnv env = ref *Jni.env;

        if (!Init(ref env))
            return;

        JValue* args = stackalloc JValue[3];
        args[0].D = x;
        args[1].D = y;
        args[2].D = z;

        env.CallVoidMethodA(entity, method, args);
    }
}
