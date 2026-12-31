using Mezza.NetHandlerPlayClient;

namespace Mezza.Network;

public sealed unsafe class TheChannel : MSDK
{
    private static readonly GetNetworkManager get_network_manager = new GetNetworkManager();

    public TheChannel() : base("ek", "k", "Lio/netty/channel/Channel;")
    {
    }

    protected override JObject* Read(ref JniEnv env)
    {
        JObject* manager = get_network_manager.Current;

        if (manager == null)
            return null;

        return env.GetObjectField(manager, field);
    }
}
