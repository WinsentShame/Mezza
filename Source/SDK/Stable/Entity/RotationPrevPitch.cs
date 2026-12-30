using Mezza.Minecraft;

namespace Mezza.Entity;

public sealed unsafe class RotationPrevPitch : MSDK
{
    private static readonly ThePlayer the_player = new ThePlayer();

    public RotationPrevPitch() : base("pk", "B", "F")
    {
    }

    protected override float ReadFloat(ref JniEnv env)
    {
        JObject* entity = the_player.Current;

        if (entity == null)
            return 0;

        return env.GetFloatField(entity, field);
    }

    public float Get(JObject* entity)
    {
        if (Jni.env == null || entity == null)
            return 0;

        ref JniEnv env = ref *Jni.env;

        if (!Init(ref env))
            return 0;

        return env.GetFloatField(entity, field);
    }

    public void Set(JObject* entity, float value)
    {
        if (Jni.env == null || entity == null)
            return;

        ref JniEnv env = ref *Jni.env;

        if (!Init(ref env))
            return;

        env.SetFloatField(entity, field, value);
    }
}
