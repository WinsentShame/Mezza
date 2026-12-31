namespace Mezza.NetHandlerPlayClient;

public sealed unsafe class GetNetworkManager : MSDK
{
    private static readonly TheSendQueue send_queue = new TheSendQueue();

    public GetNetworkManager() : base("bcy", "a", "()Lek;")
    {
    }

    protected override JObject* Read(ref JniEnv env)
    {
        JObject* handler = send_queue.Current;

        if (handler == null)
            return null;

        return env.CallObjectMethod(handler, method);
    }
}
