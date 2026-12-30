using Mezza.Minecraft;

namespace Mezza.World;

public sealed unsafe class PlayerList : MSDK
{
    private static readonly TheWorld the_world = new TheWorld();

    private static JMethodID* list_size;
    private static JMethodID* list_get;
    private static JClass* player_class;

    public PlayerList() : base("adm", "j", "Ljava/util/List;")
    {
    }

    protected override JObject* Read(ref JniEnv env)
    {
        JObject* world = the_world.Current;

        if (world == null)
            return null;

        return env.GetObjectField(world, field);
    }

    private static bool InitList(ref JniEnv env, JObject* list)
    {
        if (list_size != null)
            return true;

        if (player_class == null)
        {
            player_class = ClassLoader.FindClass("bew");

            if (player_class == null)
                return false;
        }

        JClass* cls = env.GetObjectClass(list);

        if (cls == null)
            return false;

        list_size = env.GetMethodID(cls, "size", "()I");
        list_get = env.GetMethodID(cls, "get", "(I)Ljava/lang/Object;");

        if (list_size == null || list_get == null)
        {
            env.ExceptionClear();
            return false;
        }

        return true;
    }

    public int Size(JObject* list)
    {
        if (Jni.env == null || list == null)
            return 0;

        ref JniEnv env = ref *Jni.env;

        if (!InitList(ref env, list))
            return 0;

        return env.CallIntMethod(list, list_size);
    }

    public JObject* Get(JObject* list, int index)
    {
        if (Jni.env == null || list == null)
            return null;

        ref JniEnv env = ref *Jni.env;

        if (!InitList(ref env, list))
            return null;

        JValue arg = default;
        arg.I = index;

        return env.CallObjectMethodA(list, list_get, &arg);
    }

    public bool IsPlayer(JObject* entity)
    {
        if (Jni.env == null || entity == null)
            return false;

        ref JniEnv env = ref *Jni.env;

        if (player_class == null)
        {
            player_class = ClassLoader.FindClass("bew");

            if (player_class == null)
                return false;
        }

        return env.IsInstanceOf(entity, player_class);
    }
}
