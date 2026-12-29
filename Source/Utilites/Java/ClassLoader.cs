namespace Mezza;

public static unsafe class ClassLoader
{
    public static JObject* game_loader;

    private static JClass* thread_cls, map_cls, set_cls, iter_cls, entry_cls, loader_cls;
    private static JMethodID* get_all_stack_traces, get_current_thread, entry_set, iterator, has_next, next, get_key, get_context_cl, load_class;
    private static bool inited;

    private static bool Init()
    {
        if (inited) return true;

        ref JniEnv env = ref *Jni.env;

        thread_cls = GlobalClass(ref env, "java/lang/Thread");
        map_cls = GlobalClass(ref env, "java/util/Map");
        set_cls = GlobalClass(ref env, "java/util/Set");
        iter_cls = GlobalClass(ref env, "java/util/Iterator");
        entry_cls = GlobalClass(ref env, "java/util/Map$Entry");
        loader_cls = GlobalClass(ref env, "java/lang/ClassLoader");

        get_all_stack_traces = env.GetStaticMethodID(thread_cls, "getAllStackTraces", "()Ljava/util/Map;");
        get_current_thread = env.GetStaticMethodID(thread_cls, "currentThread", "()Ljava/lang/Thread;");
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
                 && get_current_thread != null
                 && entry_set != null && iterator != null && has_next != null && next != null
                 && get_key != null && get_context_cl != null && load_class != null;
        return inited;
    }

    private static JClass* GlobalClass(ref JniEnv env, string name)
    {
        JClass* cls = env.FindClass(name);
        if (cls == null)
            return null;

        return (JClass*)env.NewGlobalRef((JObject*)cls);
    }

    private static JClass* TryLoad(ref JniEnv env, JObject* loader, string class_name)
    {
        JString* jname = env.NewStringUTF(class_name);
        JValue jv = default;
        jv.L = (JObject*)jname;
        JClass* cls = (JClass*)env.CallObjectMethodA(loader, load_class, &jv);

        if (env.ExceptionCheck()) { env.ExceptionClear(); return null; }
        if (cls == null) return null;

        return (JClass*)env.NewGlobalRef((JObject*)cls);
    }

    public static JClass* FindClass(string class_name)
    {
        if (!Init()) return null;

        ref JniEnv env = ref *Jni.env;

        JObject* current = env.CallStaticObjectMethod(thread_cls, get_current_thread);
        if (current != null)
        {
            JObject* current_loader = env.CallObjectMethod(current, get_context_cl);
            if (current_loader != null)
            {
                JClass* own = TryLoad(ref env, current_loader, class_name);
                if (own != null)
                    return own;
            }
        }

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

            JClass* cls = TryLoad(ref env, cl, class_name);
            if (cls == null) continue;

            game_loader = env.NewGlobalRef(cl);
            return cls;
        }

        return null;
    }
}
