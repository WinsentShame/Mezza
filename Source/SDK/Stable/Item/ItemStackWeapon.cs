using System.Runtime.InteropServices;

namespace Mezza.Item;

public static unsafe class ItemStackWeapon
{
    private static JClass* clazz;
    private static JMethodID* get_unlocalized_name;

    private static bool Init(ref JniEnv env)
    {
        if (clazz != null)
            return true;

        JClass* cls = ClassLoader.FindClass("zx");

        if (cls == null)
            return false;

        get_unlocalized_name = env.GetMethodID(cls, "a", "()Ljava/lang/String;");

        if (get_unlocalized_name == null)
            return false;

        clazz = cls;
        return true;
    }

    public static bool IsWeapon(JObject* stack)
    {
        if (Jni.env == null || stack == null)
            return false;

        ref JniEnv env = ref *Jni.env;

        if (!Init(ref env))
            return false;

        JObject* name = env.CallObjectMethod(stack, get_unlocalized_name);

        if (name == null)
            return false;

        string text = ReadString(name);

        return text.Contains("sword", StringComparison.OrdinalIgnoreCase)
            || text.Contains("axe", StringComparison.OrdinalIgnoreCase);
    }

    private static string ReadString(JObject* str)
    {
        ref JniEnv env = ref *Jni.env;

        byte* chars = env.GetStringUTFChars((JString*)str, null);

        if (chars == null)
            return "";

        string text = Marshal.PtrToStringUTF8((nint)chars) ?? "";

        env.ReleaseStringUTFChars((JString*)str, chars);

        return text;
    }
}
