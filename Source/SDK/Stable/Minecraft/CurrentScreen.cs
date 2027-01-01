using Mezza.Minecraft;

namespace Mezza.Minecraft;

public static unsafe class CurrentScreen
{
    private static readonly GetMinecraft get_minecraft = new GetMinecraft();

    private static JClass* class_class;
    private static JClass* field_class;
    private static JMethodID* get_declared_field;
    private static JMethodID* field_get;
    private static JObject* screen_field;
    private static bool inited;

    private static bool Init(ref JniEnv env)
    {
        if (inited)
            return true;

        class_class = env.FindClass("java/lang/Class");
        field_class = env.FindClass("java/lang/reflect/Field");

        if (class_class == null || field_class == null)
            return false;

        get_declared_field = env.GetMethodID(class_class, "getDeclaredField", "(Ljava/lang/String;)Ljava/lang/reflect/Field;");
        field_get = env.GetMethodID(field_class, "get", "(Ljava/lang/Object;)Ljava/lang/Object;");

        if (get_declared_field == null || field_get == null)
            return false;

        JObject* mc = get_minecraft.Current;

        if (mc == null)
            return false;

        JClass* mc_class = env.GetObjectClass(mc);
        JString* name = env.NewStringUTF("m");
        JValue arg = default;
        arg.L = (JObject*)name;
        JObject* f = env.CallObjectMethodA((JObject*)mc_class, get_declared_field, &arg);

        if (f == null)
        {
            env.ExceptionClear();
            return false;
        }

        screen_field = env.NewGlobalRef(f);
        inited = true;
        return true;
    }

    public static bool IsOpen()
    {
        if (Jni.env == null)
            return false;

        ref JniEnv env = ref *Jni.env;

        if (!Init(ref env))
            return false;

        JObject* mc = get_minecraft.Current;

        if (mc == null)
            return false;

        JValue arg = default;
        arg.L = mc;
        JObject* screen = env.CallObjectMethodA(screen_field, field_get, &arg);

        return screen != null;
    }
}
