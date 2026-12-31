using Mezza.Minecraft;

namespace Mezza.NetHandlerPlayClient;

public sealed unsafe class TheSendQueue : MSDK
{
    private static readonly ThePlayer the_player = new ThePlayer();

    public TheSendQueue() : base("bew", "a", "Lbcy;")
    {
    }

    protected override JObject* Read(ref JniEnv env)
    {
        JObject* player = the_player.Current;

        if (player == null)
            return null;

        return env.GetObjectField(player, field);
    }
}
