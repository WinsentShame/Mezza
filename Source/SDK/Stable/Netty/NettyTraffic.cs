using Mezza.Util;

namespace Mezza.Netty;

public static unsafe class NettyTraffic
{
    private const string handler_name = "mezza_delay";

    private static JClass* channel_cls;
    private static JClass* pipeline_cls;
    private static JClass* handler_cls;
    private static JMethodID* channel_pipeline;
    private static JMethodID* pipeline_get;
    private static JMethodID* pipeline_add_first;
    private static JMethodID* pipeline_remove;
    private static JMethodID* handler_ctor;
    private static JString* handler_name_str;
    private static bool inited;
    private static bool init_logged;
    private static long last_apply_log;

    private static bool Init(ref JniEnv env)
    {
        if (inited)
            return true;

        channel_cls = ClassLoader.FindClass("io.netty.channel.Channel");
        pipeline_cls = ClassLoader.FindClass("io.netty.channel.ChannelPipeline");
        handler_cls = ClassLoader.FindClass("io.netty.handler.traffic.ChannelTrafficShapingHandler");

        if (channel_cls == null || pipeline_cls == null || handler_cls == null)
        {
            if (!init_logged)
            {
                init_logged = true;
                Log.Info($"fl init ch={channel_cls != null} pl={pipeline_cls != null} hd={handler_cls != null}");
            }

            return false;
        }

        channel_pipeline = env.GetMethodID(channel_cls, "pipeline", "()Lio/netty/channel/ChannelPipeline;");
        pipeline_get = env.GetMethodID(pipeline_cls, "get", "(Ljava/lang/String;)Lio/netty/channel/ChannelHandler;");
        pipeline_add_first = env.GetMethodID(pipeline_cls, "addFirst", "(Ljava/lang/String;Lio/netty/channel/ChannelHandler;)Lio/netty/channel/ChannelPipeline;");
        pipeline_remove = env.GetMethodID(pipeline_cls, "remove", "(Ljava/lang/String;)Lio/netty/channel/ChannelHandler;");
        handler_ctor = env.GetMethodID(handler_cls, "<init>", "(JJJJ)V");

        if (channel_pipeline == null || pipeline_get == null || pipeline_add_first == null || pipeline_remove == null || handler_ctor == null)
        {
            if (!init_logged)
            {
                init_logged = true;
                Log.Info($"fl init mid m1={channel_pipeline != null} m2={pipeline_get != null} m3={pipeline_add_first != null} m4={pipeline_remove != null} ctor={handler_ctor != null}");
            }

            return false;
        }

        handler_name_str = (JString*)env.NewGlobalRef((JObject*)env.NewStringUTF(handler_name));
        inited = handler_name_str != null;

        if (!init_logged)
        {
            init_logged = true;
            Log.Info($"fl init ok={inited}");
        }

        return inited;
    }

    public static bool Has(JObject* channel)
    {
        if (Jni.env == null || channel == null)
            return false;

        ref JniEnv env = ref *Jni.env;

        if (!Init(ref env))
            return false;

        JObject* pipeline = env.CallObjectMethod(channel, channel_pipeline);

        if (pipeline == null)
            return false;

        JValue arg = default;
        arg.L = (JObject*)handler_name_str;

        return env.CallObjectMethodA(pipeline, pipeline_get, &arg) != null;
    }

    public static void Apply(JObject* channel, long delay_ms)
    {
        if (Jni.env == null || channel == null)
            return;

        ref JniEnv env = ref *Jni.env;

        if (!Init(ref env))
            return;

        JObject* pipeline = env.CallObjectMethod(channel, channel_pipeline);

        if (pipeline == null)
            return;

        JValue arg = default;
        arg.L = (JObject*)handler_name_str;
        JObject* existing = env.CallObjectMethodA(pipeline, pipeline_get, &arg);

        if (existing != null)
            env.CallObjectMethodA(pipeline, pipeline_remove, &arg);

        if (delay_ms <= 0)
            return;

        JValue* args = stackalloc JValue[4];
        args[0].J = 1L;
        args[1].J = 0L;
        args[2].J = 1000L;
        args[3].J = delay_ms;

        JObject* created = env.NewObjectA(handler_cls, handler_ctor, args);

        if (created == null)
        {
            env.ExceptionClear();
        }
        else
        {
            JValue* add_args = stackalloc JValue[2];
            add_args[0].L = (JObject*)handler_name_str;
            add_args[1].L = created;

            env.CallObjectMethodA(pipeline, pipeline_add_first, add_args);
        }

        long now = Environment.TickCount64;

        if (now - last_apply_log > 500)
        {
            last_apply_log = now;
            Log.Info($"fl apply delay={delay_ms} pipe={pipeline != null} created={created != null}");
        }
    }
}
