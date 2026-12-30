using Mezza.Minecraft;

namespace Mezza.EntityPlayer;

public sealed unsafe class GetHeldItem : MSDK
{
    private static readonly ThePlayer the_player = new ThePlayer();

    public GetHeldItem() : base("wn", "bA", "()Lzx;")
    {
    }

    protected override JObject* Read(ref JniEnv env)
    {
        JObject* player = the_player.Current;

        if (player == null)
            return null;

        return env.CallObjectMethod(player, method);
    }
}
