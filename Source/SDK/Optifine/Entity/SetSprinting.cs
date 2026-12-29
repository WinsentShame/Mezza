using Mezza.Minecraft;

namespace Mezza.Entity;

public sealed unsafe class SetSprinting : MSDK
{
    private static readonly ThePlayer the_player = new ThePlayer();

    public SetSprinting() : base("pk", "d", "(Z)V")
    {
    }

    protected override void WriteBoolean(ref JniEnv env, bool value)
    {
        JObject* entity = the_player.Current;

        if (entity == null)
            return;

        JValue arg = default;
        arg.Z = value ? (byte)1 : (byte)0;

        env.CallVoidMethodA(entity, method, &arg);
    }
}
