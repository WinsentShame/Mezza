namespace Mezza.Util;

public static unsafe class Vec3
{
    private static JClass* clazz;
    private static JMethodID* ctor;

    private static bool Init(ref JniEnv env)
    {
        if (clazz != null)
            return true;

        JClass* cls = ClassLoader.FindClass("aui");

        if (cls == null)
            return false;

        ctor = env.GetMethodID(cls, "<init>", "(DDD)V");

        if (ctor == null)
            return false;

        clazz = cls;
        return true;
    }

    public static JObject* New(double x, double y, double z)
    {
        if (Jni.env == null)
            return null;

        ref JniEnv env = ref *Jni.env;

        if (!Init(ref env))
            return null;

        JValue* args = stackalloc JValue[3];
        args[0].D = x;
        args[1].D = y;
        args[2].D = z;

        return env.NewObjectA(clazz, ctor, args);
    }
}
