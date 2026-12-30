using Mezza.Minecraft;

namespace Mezza.World;

public sealed unsafe class IsAirBlock : MSDK
{
    private static readonly TheWorld the_world = new TheWorld();

    public IsAirBlock() : base("adm", "d", "(Lcj;)Z")
    {
    }

    public bool Check(JObject* pos)
    {
        if (Jni.env == null)
            return false;

        ref JniEnv env = ref *Jni.env;

        if (!Init(ref env))
            return false;

        JObject* world = the_world.Current;

        if (world == null)
            return false;

        JValue arg = default;
        arg.L = pos;

        return env.CallBooleanMethodA(world, method, &arg);
    }
}
