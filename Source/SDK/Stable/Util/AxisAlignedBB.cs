namespace Mezza.Util;

public static unsafe class AxisAlignedBB
{
    private static JClass* clazz;
    private static JFieldID* min_x_field;
    private static JFieldID* min_y_field;
    private static JFieldID* min_z_field;
    private static JFieldID* max_x_field;
    private static JFieldID* max_y_field;
    private static JFieldID* max_z_field;

    private static bool Init(ref JniEnv env)
    {
        if (clazz != null)
            return true;

        JClass* cls = ClassLoader.FindClass("aug");

        if (cls == null)
            return false;

        min_x_field = env.GetFieldID(cls, "a", "D");
        min_y_field = env.GetFieldID(cls, "b", "D");
        min_z_field = env.GetFieldID(cls, "c", "D");
        max_x_field = env.GetFieldID(cls, "d", "D");
        max_y_field = env.GetFieldID(cls, "e", "D");
        max_z_field = env.GetFieldID(cls, "f", "D");

        if (min_x_field == null || min_y_field == null || min_z_field == null
            || max_x_field == null || max_y_field == null || max_z_field == null)
            return false;

        clazz = cls;
        return true;
    }

    public static void SetBounds(JObject* box, double min_x, double min_y, double min_z, double max_x, double max_y, double max_z)
    {
        if (Jni.env == null || box == null)
            return;

        ref JniEnv env = ref *Jni.env;

        if (!Init(ref env))
            return;

        env.SetDoubleField(box, min_x_field, min_x);
        env.SetDoubleField(box, min_y_field, min_y);
        env.SetDoubleField(box, min_z_field, min_z);
        env.SetDoubleField(box, max_x_field, max_x);
        env.SetDoubleField(box, max_y_field, max_y);
        env.SetDoubleField(box, max_z_field, max_z);
    }

    public static double MinX(JObject* box)
    {
        if (Jni.env == null || box == null)
            return 0;

        ref JniEnv env = ref *Jni.env;

        if (!Init(ref env))
            return 0;

        return env.GetDoubleField(box, min_x_field);
    }

    public static double MinY(JObject* box)
    {
        if (Jni.env == null || box == null)
            return 0;

        ref JniEnv env = ref *Jni.env;

        if (!Init(ref env))
            return 0;

        return env.GetDoubleField(box, min_y_field);
    }

    public static double MinZ(JObject* box)
    {
        if (Jni.env == null || box == null)
            return 0;

        ref JniEnv env = ref *Jni.env;

        if (!Init(ref env))
            return 0;

        return env.GetDoubleField(box, min_z_field);
    }

    public static double MaxX(JObject* box)
    {
        if (Jni.env == null || box == null)
            return 0;

        ref JniEnv env = ref *Jni.env;

        if (!Init(ref env))
            return 0;

        return env.GetDoubleField(box, max_x_field);
    }

    public static double MaxY(JObject* box)
    {
        if (Jni.env == null || box == null)
            return 0;

        ref JniEnv env = ref *Jni.env;

        if (!Init(ref env))
            return 0;

        return env.GetDoubleField(box, max_y_field);
    }

    public static double MaxZ(JObject* box)
    {
        if (Jni.env == null || box == null)
            return 0;

        ref JniEnv env = ref *Jni.env;

        if (!Init(ref env))
            return 0;

        return env.GetDoubleField(box, max_z_field);
    }

}
