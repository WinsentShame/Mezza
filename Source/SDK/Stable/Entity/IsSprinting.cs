using Mezza.Minecraft;

namespace Mezza.Entity;

public sealed unsafe class IsSprinting : MSDK
{
    private static readonly ThePlayer the_player = new ThePlayer();

    public IsSprinting() : base("pk", "aw", "()Z")
    {
    }

    protected override bool ReadBoolean(ref JniEnv env)
    {
        JObject* entity = the_player.Current;

        if (entity == null)
            return false;

        return env.CallBooleanMethod(entity, method);
    }
}
