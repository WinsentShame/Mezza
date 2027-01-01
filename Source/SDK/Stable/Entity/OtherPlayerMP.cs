namespace Mezza.Entity;

public static unsafe class OtherPlayerMP
{
    private static JClass* clazz;
    private static JFieldID* pos_x_field;
    private static JFieldID* pos_y_field;
    private static JFieldID* pos_z_field;
    private static JFieldID* increments_field;

    private static bool Init(ref JniEnv env)
    {
        if (clazz != null)
            return true;

        JClass* cls = ClassLoader.FindClass("bex");

        if (cls == null)
            return false;

        pos_x_field = env.GetFieldID(cls, "c", "D");
        pos_y_field = env.GetFieldID(cls, "d", "D");
        pos_z_field = env.GetFieldID(cls, "e", "D");
        increments_field = env.GetFieldID(cls, "b", "I");

        if (pos_x_field == null || pos_y_field == null || pos_z_field == null || increments_field == null)
        {
            env.ExceptionClear();
            return false;
        }

        clazz = cls;
        return true;
    }

    public static void Hold(JObject* entity, double x, double y, double z)
    {
        if (Jni.env == null || entity == null)
            return;

        ref JniEnv env = ref *Jni.env;

        if (!Init(ref env))
            return;

        if (env.GetDoubleField(entity, pos_x_field) != x)
            env.SetDoubleField(entity, pos_x_field, x);

        if (env.GetDoubleField(entity, pos_y_field) != y)
            env.SetDoubleField(entity, pos_y_field, y);

        if (env.GetDoubleField(entity, pos_z_field) != z)
            env.SetDoubleField(entity, pos_z_field, z);

        env.SetIntField(entity, increments_field, 0);
    }
}
