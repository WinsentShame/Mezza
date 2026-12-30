using Mezza.Minecraft;

namespace Mezza.Util;

public sealed unsafe class TimerPartialTicks : MSDK
{
    private static readonly TheTimer the_timer = new TheTimer();

    public TimerPartialTicks() : base("avl", "c", "F")
    {
    }

    protected override float ReadFloat(ref JniEnv env)
    {
        JObject* timer = the_timer.Current;

        if (timer == null)
            return 0;

        return env.GetFloatField(timer, field);
    }
}
