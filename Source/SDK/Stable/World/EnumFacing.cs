namespace Mezza.World;

public static unsafe class EnumFacing
{
    private static JClass* clazz;
    private static JMethodID* values_method;
    private static JMethodID* get_opposite;
    private static JMethodID* get_front_x;
    private static JMethodID* get_front_y;
    private static JMethodID* get_front_z;

    private static bool Init(ref JniEnv env)
    {
        if (clazz != null)
            return true;

        JClass* cls = ClassLoader.FindClass("cq");

        if (cls == null)
            return false;

        values_method = env.GetStaticMethodID(cls, "values", "()[Lcq;");
        get_opposite = env.GetMethodID(cls, "d", "()Lcq;");
        get_front_x = env.GetMethodID(cls, "g", "()I");
        get_front_y = env.GetMethodID(cls, "h", "()I");
        get_front_z = env.GetMethodID(cls, "i", "()I");

        if (values_method == null || get_opposite == null || get_front_x == null || get_front_y == null || get_front_z == null)
            return false;

        clazz = cls;
        return true;
    }

    public static JObjectArray* Values()
    {
        if (Jni.env == null)
            return null;

        ref JniEnv env = ref *Jni.env;

        if (!Init(ref env))
            return null;

        return (JObjectArray*)env.CallStaticObjectMethod(clazz, values_method);
    }

    public static JObject* GetOpposite(JObject* face)
    {
        if (Jni.env == null)
            return null;

        ref JniEnv env = ref *Jni.env;

        if (!Init(ref env))
            return null;

        return env.CallObjectMethod(face, get_opposite);
    }

    public static int GetFrontX(JObject* face)
    {
        if (Jni.env == null)
            return 0;

        ref JniEnv env = ref *Jni.env;

        if (!Init(ref env))
            return 0;

        return env.CallIntMethod(face, get_front_x);
    }

    public static int GetFrontY(JObject* face)
    {
        if (Jni.env == null)
            return 0;

        ref JniEnv env = ref *Jni.env;

        if (!Init(ref env))
            return 0;

        return env.CallIntMethod(face, get_front_y);
    }

    public static int GetFrontZ(JObject* face)
    {
        if (Jni.env == null)
            return 0;

        ref JniEnv env = ref *Jni.env;

        if (!Init(ref env))
            return 0;

        return env.CallIntMethod(face, get_front_z);
    }
}
