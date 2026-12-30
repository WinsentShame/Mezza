using Mezza.Minecraft;

namespace Mezza.Entity;

public sealed unsafe class PosZ : MSDK
{
    private static readonly ThePlayer the_player = new ThePlayer();

    public PosZ() : base("pk", "u", "D")
    {
    }

    protected override double ReadDouble(ref JniEnv env)
    {
        JObject* entity = the_player.Current;

        if (entity == null)
            return 0;

        return env.GetDoubleField(entity, field);
    }

    public double Get(JObject* entity)
    {
        if (Jni.env == null || entity == null)
            return 0;

        ref JniEnv env = ref *Jni.env;

        if (!Init(ref env))
            return 0;

        return env.GetDoubleField(entity, field);
    }
}
