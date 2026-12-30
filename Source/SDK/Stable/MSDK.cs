namespace Mezza;

public abstract unsafe class MSDK
{
    private static readonly Dictionary<string, nint> classes = new();

    protected readonly string class_name;
    protected readonly string member_name;
    protected readonly string descriptor;
    protected readonly bool is_static;

    protected JClass* clazz;
    protected JMethodID* method;
    protected JFieldID* field;

    private bool inited;

    protected MSDK(string class_name, string member_name, string descriptor, bool is_static = false)
    {
        this.class_name = class_name;
        this.member_name = member_name;
        this.descriptor = descriptor;
        this.is_static = is_static;
    }

    protected bool Init(ref JniEnv env)
    {
        if (inited)
            return true;

        if (clazz == null)
        {
            if (classes.TryGetValue(class_name, out nint cached))
            {
                clazz = (JClass*)cached;
            }
            else
            {
                clazz = ClassLoader.FindClass(class_name);

                if (clazz == null)
                    return false;

                classes[class_name] = (nint)clazz;
            }
        }

        if (descriptor.StartsWith("("))
        {
            method = is_static
                ? env.GetStaticMethodID(clazz, member_name, descriptor)
                : env.GetMethodID(clazz, member_name, descriptor);

            if (method == null)
                return false;
        }
        else
        {
            field = env.GetFieldID(clazz, member_name, descriptor);

            if (field == null)
                return false;
        }

        inited = true;
        return true;
    }

    protected virtual JObject* Read(ref JniEnv env) => null;

    public JObject* Current
    {
        get
        {
            if (Jni.env == null)
                return null;

            ref JniEnv env = ref *Jni.env;

            if (!Init(ref env))
                return null;

            return Read(ref env);
        }
    }

    protected virtual bool ReadBoolean(ref JniEnv env) => false;

    public bool Boolean
    {
        get
        {
            if (Jni.env == null)
                return false;

            ref JniEnv env = ref *Jni.env;

            if (!Init(ref env))
                return false;

            return ReadBoolean(ref env);
        }
    }

    protected virtual void WriteBoolean(ref JniEnv env, bool value) { }

    public void SetBoolean(bool value)
    {
        if (Jni.env == null)
            return;

        ref JniEnv env = ref *Jni.env;

        if (!Init(ref env))
            return;

        WriteBoolean(ref env, value);
    }

    protected virtual double ReadDouble(ref JniEnv env) => 0;

    public double Double
    {
        get
        {
            if (Jni.env == null)
                return 0;

            ref JniEnv env = ref *Jni.env;

            if (!Init(ref env))
                return 0;

            return ReadDouble(ref env);
        }
    }

    protected virtual float ReadFloat(ref JniEnv env) => 0;

    public float Float
    {
        get
        {
            if (Jni.env == null)
                return 0;

            ref JniEnv env = ref *Jni.env;

            if (!Init(ref env))
                return 0;

            return ReadFloat(ref env);
        }
    }
}
