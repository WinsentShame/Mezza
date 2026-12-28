namespace Mezza;

public static unsafe class ClassLoader
{
    public static JObject* game_loader;

    private static JClass* thread_cls, map_cls, set_cls, iter_cls, entry_cls, loader_cls;
    private static JMethodID* get_all_stack_traces, entry_set, iterator, has_next, next, get_key, get_context_cl, load_class;
    private static bool inited;

    private static bool Init()
    {
        if (inited) return true;

        JniEnv env = *Jni.env;

        thread_cls = env.FindClass("java/lang/Thread");
        map_cls = env.FindClass("java/util/Map");
        set_cls = env.FindClass("java/util/Set");
        iter_cls = env.FindClass("java/util/Iterator");
        entry_cls = env.FindClass("java/util/Map$Entry");
        loader_cls = env.FindClass("java/lang/ClassLoader");

        get_all_stack_traces = env.GetStaticMethodID(thread_cls, "getAllStackTraces", "()Ljava/util/Map;");
        entry_set = env.GetMethodID(map_cls, "entrySet", "()Ljava/util/Set;");
        iterator = env.GetMethodID(set_cls, "iterator", "()Ljava/util/Iterator;");
        has_next = env.GetMethodID(iter_cls, "hasNext", "()Z");
        next = env.GetMethodID(iter_cls, "next", "()Ljava/lang/Object;");
        get_key = env.GetMethodID(entry_cls, "getKey", "()Ljava/lang/Object;");
        get_context_cl = env.GetMethodID(thread_cls, "getContextClassLoader", "()Ljava/lang/ClassLoader;");
        load_class = env.GetMethodID(loader_cls, "loadClass", "(Ljava/lang/String;)Ljava/lang/Class;");

        env.ExceptionClear();

        inited = thread_cls != null && map_cls != null && set_cls != null && iter_cls != null
                 && entry_cls != null && loader_cls != null && get_all_stack_traces != null
                 && entry_set != null && iterator != null && has_next != null && next != null
                 && get_key != null && get_context_cl != null && load_class != null;
        return inited;
    }

    public static JClass* FindClass(string class_name)
    {
        if (!Init()) return null;
        JniEnv env = *Jni.env;

        JObject* map = env.CallStaticObjectMethod(thread_cls, get_all_stack_traces);
        if (map == null) { env.ExceptionClear(); return null; }

        JObject* set = env.CallObjectMethod(map, entry_set);
        if (set == null) { env.ExceptionClear(); return null; }

        JObject* it = env.CallObjectMethod(set, iterator);
        if (it == null) { env.ExceptionClear(); return null; }

        for (int i = 0; i < 4096; i++)
        {
            bool has = env.CallBooleanMethod(it, has_next);
            if (env.ExceptionCheck()) { env.ExceptionClear(); break; }
            if (!has) break;

            JObject* entry = env.CallObjectMethod(it, next);
            if (env.ExceptionCheck()) { env.ExceptionClear(); break; }
            if (entry == null) break;

            JObject* thread = env.CallObjectMethod(entry, get_key);
            if (thread == null) continue;

            JObject* cl = env.CallObjectMethod(thread, get_context_cl);
            if (cl == null) continue;

            JString* jname = env.NewStringUTF(class_name);
            JValue jv = default;
            jv.L = (JObject*)jname;
            JClass* cls = (JClass*)env.CallObjectMethodA(cl, load_class, &jv);

            if (env.ExceptionCheck()) { env.ExceptionClear(); continue; }
            if (cls == null) continue;

            game_loader = env.NewGlobalRef(cl);
            return (JClass*)env.NewGlobalRef((JObject*)cls);
        }

        return null;
    }
}
