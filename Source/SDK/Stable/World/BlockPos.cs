namespace Mezza.World;

public static unsafe class BlockPos
{
    private static JClass* clazz;
    private static JMethodID* ctor;
    private static JMethodID* offset_face;

    private static bool Init(ref JniEnv env)
    {
        if (clazz != null)
            return true;

        JClass* cls = ClassLoader.FindClass("cj");

        if (cls == null)
            return false;

        ctor = env.GetMethodID(cls, "<init>", "(III)V");
        offset_face = env.GetMethodID(cls, "a", "(Lcq;)Lcj;");

        if (ctor == null)
            return false;

        clazz = cls;
        return true;
    }

    public static JObject* Offset(JObject* pos, JObject* face)
    {
        if (Jni.env == null)
            return null;

        ref JniEnv env = ref *Jni.env;

        if (!Init(ref env))
            return null;

        JValue arg = default;
        arg.L = face;

        return env.CallObjectMethodA(pos, offset_face, &arg);
    }

    public static JObject* New(int x, int y, int z)
    {
        if (Jni.env == null)
            return null;

        ref JniEnv env = ref *Jni.env;

        if (!Init(ref env))
            return null;

        JValue* args = stackalloc JValue[3];
        args[0].I = x;
        args[1].I = y;
        args[2].I = z;

        return env.NewObjectA(clazz, ctor, args);
    }
}
